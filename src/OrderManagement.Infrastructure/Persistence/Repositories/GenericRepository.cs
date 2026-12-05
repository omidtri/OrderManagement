using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence.Context;
using System.Linq.Expressions;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity> where TEntity : class
{
    private readonly ApplicationDbContext _context;

    private readonly DbSet<TEntity> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public IQueryable<TEntity> Get(
       Expression<Func<TEntity, bool>> predicate = null,
      bool asNoTracking = true,
       params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _dbSet;

        if (predicate != null)
            query = query.Where(predicate);

        if (includes != null)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        return asNoTracking
            ? query.AsNoTracking()
            : query;
    }

    public async Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            predicate,
            cancellationToken);
    }

    public void Insert(TEntity entity) => _dbSet.Add(entity);

    public void BulkInsert(IEnumerable<TEntity> entities) => _dbSet.AddRange(entities);

    public void Update(TEntity entity) => _dbSet.Update(entity);

    public void BulkUpdate(IEnumerable<TEntity> entities) => _dbSet.UpdateRange(entities);

    public async Task InsertAsync(TEntity entity, CancellationToken cancellationToken) => await _dbSet.AddAsync(entity, cancellationToken);

    public async Task BulkInsertAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken) => await _dbSet.AddRangeAsync(entities, cancellationToken);

    public async Task<IDisposable> BeginTransactionAsync(CancellationToken cancellationToken = default)
        => await _context.Database.BeginTransactionAsync(cancellationToken);

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        => await _context.Database.RollbackTransactionAsync(cancellationToken);

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        => await _context.Database.CommitTransactionAsync(cancellationToken);

    public void Delete(TEntity entity) => _dbSet.Remove(entity);

    public void DeleteRange(IEnumerable<TEntity> entities)
        => _dbSet.RemoveRange(entities);
}