using FinanceTracker.Core.Interfaces;
using FinanceTracker.Infrastructure.Data;
using FinanceTracker.Infrastructure.Repositories;

namespace FinanceTracker.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public ITransactionRepository Transactions { get; }
    public ICategoryRepository Categories { get; }
    public IUserRepository Users { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Transactions = new TransactionRepository(context);
        Categories = new CategoryRepository(context);
        Users = new UserRepository(context);
    }

    public async Task<int> SaveChangesAsync() =>
        await _context.SaveChangesAsync();

    public void Dispose() =>
        _context.Dispose();
}
