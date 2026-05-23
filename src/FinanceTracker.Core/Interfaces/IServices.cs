using FinanceTracker.Core.DTOs;

namespace FinanceTracker.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}

public interface ITransactionService
{
    Task<IEnumerable<TransactionResponse>> GetAllAsync(int userId);
    Task<TransactionResponse?> GetByIdAsync(int id, int userId);
    Task<TransactionResponse> CreateAsync(int userId, CreateTransactionRequest request);
    Task<TransactionResponse> UpdateAsync(int id, int userId, UpdateTransactionRequest request);
    Task DeleteAsync(int id, int userId);
    Task<BalanceSummaryResponse> GetSummaryAsync(int userId);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryResponse>> GetAllAsync(int userId);
    Task<CategoryResponse> CreateAsync(int userId, CreateCategoryRequest request);
    Task<CategoryResponse> UpdateAsync(int id, int userId, UpdateCategoryRequest request);
    Task DeleteAsync(int id, int userId);
}
