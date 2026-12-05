using Polly.Timeout;
using Polly;
using StackExchange.Redis;
using System.Collections.Concurrent;
using System.Text.Json;

namespace OrderManagement.Infrastructure.Caching;

public static class RedisCache
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim>
        LocalLocks = new();

    private static AsyncPolicy? _resiliencePolicy;

    private static AsyncPolicy ResiliencePolicy =>
        _resiliencePolicy ??= CreateResiliencePolicy();

    private static AsyncPolicy CreateResiliencePolicy()
    {
        var options = RedisManager.Options;

        var circuitBreaker = Policy
            .Handle<RedisException>()
            .Or<TimeoutException>()
            .CircuitBreakerAsync(
                exceptionsAllowedBeforeBreaking:
                    options.CircuitBreakerFailureThreshold,
                durationOfBreak:
                    TimeSpan.FromSeconds(
                        options.CircuitBreakerDurationSeconds));

        var timeout = Policy.TimeoutAsync(
            TimeSpan.FromMilliseconds(
                options.AsyncTimeoutMilliseconds),
            TimeoutStrategy.Pessimistic);

        return Policy.WrapAsync(circuitBreaker, timeout);
    }

    private const string ReleaseLockScript = @"
        if redis.call('GET', KEYS[1]) == ARGV[1] then
            return redis.call('DEL', KEYS[1])
        else
            return 0
        end";

    public static async Task<T?> GetAsync<T>(string key) where T : class
    {
        var redisKey = BuildKey(key);

        var value = await ExecuteAsync(
            () => RedisManager.GetDatabase().StringGetAsync(redisKey));

        if (value.IsNullOrEmpty)
            return default;

        return JsonSerializer.Deserialize<T>(value!);
    }

    public static async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan expiration)
    {
        var redisKey = BuildKey(key);

        var serializedValue = JsonSerializer.Serialize(value);

        await ExecuteAsync(async () =>
        {
            await RedisManager.GetDatabase().StringSetAsync(
                redisKey,
                serializedValue,
                AddJitter(expiration));

            return true;
        });
    }

    public static async Task RemoveAsync(string key)
    {
        var redisKey = BuildKey(key);

        await ExecuteAsync(async () =>
        {
            await RedisManager.GetDatabase().KeyDeleteAsync(redisKey);
            return true;
        });
    }

    public static async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan expiration,
        CancellationToken cancellationToken = default) where T : class
    {
        var cachedValue = await GetAsync<T>(key);

        if (cachedValue is not null)
            return cachedValue;

        var localLock = LocalLocks.GetOrAdd(
            key,
            _ => new SemaphoreSlim(1, 1));

        await localLock.WaitAsync(cancellationToken);

        try
        {
            cachedValue = await GetAsync<T>(key);

            if (cachedValue is not null)
                return cachedValue;

            var lockKey = BuildKey($"lock:{key}");
            var lockToken = Guid.NewGuid().ToString("N");

            var database = RedisManager.GetDatabase();

            var lockAcquired = false;

            try
            {
                lockAcquired = await AcquireDistributedLockAsync(
                    database,
                    lockKey,
                    lockToken,
                    cancellationToken);

                if (!lockAcquired)
                {
                    for (var i = 0; i < 100; i++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        await Task.Delay(100, cancellationToken);

                        cachedValue = await GetAsync<T>(key);

                        if (cachedValue is not null)
                            return cachedValue;
                    }

                    throw new TimeoutException(
                        $"Could not acquire distributed cache lock for key '{key}'.");
                }

                cachedValue = await GetAsync<T>(key);

                if (cachedValue is not null)
                    return cachedValue;

                var result = await factory();

                await SetAsync(key, result, expiration);

                return result;
            }
            finally
            {
                if (lockAcquired)
                {
                    await ReleaseDistributedLockAsync(
                        database,
                        lockKey,
                        lockToken);
                }
            }
        }
        finally
        {
            localLock.Release();
        }
    }

    private static async Task<bool> AcquireDistributedLockAsync(
        IDatabase database,
        RedisKey lockKey,
        RedisValue lockToken,
        CancellationToken cancellationToken)
    {
        var expiry = TimeSpan.FromSeconds(
            RedisManager.Options.DistributedLockExpirySeconds);

        return await ExecuteAsync(async () =>
        {
            return await database.StringSetAsync(
                lockKey,
                lockToken,
                expiry,
                When.NotExists);
        });
    }

    private static async Task ReleaseDistributedLockAsync(
        IDatabase database,
        RedisKey lockKey,
        RedisValue lockToken)
    {
        await ExecuteAsync(async () =>
        {
            await database.ScriptEvaluateAsync(
                ReleaseLockScript,
                new RedisKey[] { lockKey },
                new RedisValue[] { lockToken });

            return true;
        });
    }

    private static TimeSpan AddJitter(TimeSpan expiration)
    {
        var jitterSeconds = Random.Shared.Next(0, 60);

        return expiration.Add(
            TimeSpan.FromSeconds(jitterSeconds));
    }

    private static string BuildKey(string key)
    {
        return $"{RedisManager.Options.InstanceName}:{key}";
    }

    private static Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
    {
        return ResiliencePolicy.ExecuteAsync(operation);
    }
}