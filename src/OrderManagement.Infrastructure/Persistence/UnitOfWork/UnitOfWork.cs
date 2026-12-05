using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence.Context;
using OrderManagement.Infrastructure.Persistence.Repositories;

namespace OrderManagement.Infrastructure.Persistence.UnitOfWork;

public class UnitOfWork 
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    private GenericRepository<Customer>? _customerRepository;
    private GenericRepository<IdempotencyRecord>? _idempotencyRecordRepository;
    private GenericRepository<Inventory>? _inventoryRepository;
    private GenericRepository<Order>? _orderRepository;
    private GenericRepository<Product>? _productRepository;
    private GenericRepository<OrderItem>? _orderItemRepository;

    public GenericRepository<Customer> CustomerRepository
        => _customerRepository ??= new GenericRepository<Customer>(_context);

    public GenericRepository<IdempotencyRecord> IdempotencyRecordRepository
    => _idempotencyRecordRepository ??= new GenericRepository<IdempotencyRecord>(_context);   

    public GenericRepository<Inventory> InventoryRepository
    => _inventoryRepository ??= new GenericRepository<Inventory>(_context);

    public GenericRepository<Order> OrderRepository
    => _orderRepository ??= new GenericRepository<Order>(_context);

    public GenericRepository<Product> ProductRepository
    => _productRepository ??= new GenericRepository<Product>(_context);

    public GenericRepository<OrderItem> OrderItemRepository
    => _orderItemRepository ??= new GenericRepository<OrderItem>(_context);


    public bool Save()
    {
        return _context.SaveChanges() > 0;
    }

    public async Task<bool> SaveAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(
            state: cancellationToken,

            operation: async (_, ct, _) =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    await operation(ct);

                    await _context.SaveChangesAsync(ct);

                    await transaction.CommitAsync(ct);

                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync(ct);
                    throw;
                }
            },

            verifySucceeded: null,
            cancellationToken: cancellationToken);
    }
}
