using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Transaction>> GetByUserIdAndDateRangeAsync(int userId, DateTime from, DateTime to);
    Task<decimal> GetBalanceByUserIdAsync(int userId);
}

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetByUserIdAsync(int userId);
    Task<Category?> GetByIdAndUserIdAsync(int id, int userId);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> ExistsByEmailAsync(string email);
}

public interface IUnitOfWork : IDisposable
{
    ITransactionRepository Transactions { get; }
    ICategoryRepository Categories { get; }
    IUserRepository Users { get; }
    Task<int> SaveChangesAsync();
}
