using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace OrderManagement.Infrastructure.Caching;

public static class RedisManager
{
    private static readonly SemaphoreSlim InitializationLock = new(1, 1);

    private static ConnectionMultiplexer? _connection;

    private static RedisOptions? _options;

    public static bool IsInitialized =>
        _connection is { IsConnected: true };

    public static RedisOptions Options =>
        _options ?? throw new InvalidOperationException(
            "Redis has not been initialized.");

    public static async Task InitializeAsync(
        IConfiguration configuration)
    {
        if (_connection != null)
            return;

        await InitializationLock.WaitAsync();

        try
        {
            if (_connection != null)
                return;

            _options = configuration
                .GetSection(RedisOptions.SectionName)
                .Get<RedisOptions>()
                ?? throw new InvalidOperationException(
                    "Redis configuration is missing.");

            var configurationOptions =
                ConfigurationOptions.Parse(_options.ConnectionString);

            configurationOptions.AbortOnConnectFail = false;
            configurationOptions.ConnectTimeout =
                _options.ConnectTimeoutMilliseconds;

            configurationOptions.SyncTimeout =
                _options.SyncTimeoutMilliseconds;

            configurationOptions.AsyncTimeout =
                _options.AsyncTimeoutMilliseconds;

            configurationOptions.ConnectRetry = 3;

            _connection = await ConnectionMultiplexer.ConnectAsync(
                configurationOptions);
        }
        finally
        {
            InitializationLock.Release();
        }
    }

    public static IDatabase GetDatabase()
    {
        if (_connection == null)
        {
            throw new InvalidOperationException(
                "Redis has not been initialized.");
        }

        return _connection.GetDatabase();
    }

    public static async Task CloseAsync()
    {
        if (_connection == null)
            return;

        await _connection.CloseAsync();
        await _connection.DisposeAsync();

        _connection = null;
    }
}