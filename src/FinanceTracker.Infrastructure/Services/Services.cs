using FinanceTracker.Core.DTOs;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinanceTracker.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork uow, IConfiguration config)
    {
        _uow = uow;
        _config = config;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _uow.Users.ExistsByEmailAsync(request.Email))
            throw new InvalidOperationException("Email already in use.");

        var user = new User
        {
            Name = request.Name,
            Email = request.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();

        return new AuthResponse(GenerateToken(user), user.Name, user.Email);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _uow.Users.GetByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        return new AuthResponse(GenerateToken(user), user.Name, user.Email);
    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _uow;

    public TransactionService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<TransactionResponse>> GetAllAsync(int userId)
    {
        var transactions = await _uow.Transactions.GetByUserIdAsync(userId);
        return transactions.Select(MapToResponse);
    }

    public async Task<TransactionResponse?> GetByIdAsync(int id, int userId)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(id);
        if (transaction == null || transaction.UserId != userId) return null;
        return MapToResponse(transaction);
    }

    public async Task<TransactionResponse> CreateAsync(int userId, CreateTransactionRequest request)
    {
        var category = await _uow.Categories.GetByIdAndUserIdAsync(request.CategoryId, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        var transaction = new Transaction
        {
            Description = request.Description,
            Amount = request.Amount,
            Type = request.Type,
            Date = request.Date,
            UserId = userId,
            CategoryId = request.CategoryId,
            Category = category
        };

        await _uow.Transactions.AddAsync(transaction);
        await _uow.SaveChangesAsync();
        return MapToResponse(transaction);
    }

    public async Task<TransactionResponse> UpdateAsync(int id, int userId, UpdateTransactionRequest request)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Transaction not found.");

        if (transaction.UserId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        var category = await _uow.Categories.GetByIdAndUserIdAsync(request.CategoryId, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        transaction.Description = request.Description;
        transaction.Amount = request.Amount;
        transaction.Type = request.Type;
        transaction.Date = request.Date;
        transaction.CategoryId = request.CategoryId;
        transaction.Category = category;

        await _uow.Transactions.UpdateAsync(transaction);
        await _uow.SaveChangesAsync();
        return MapToResponse(transaction);
    }

    public async Task DeleteAsync(int id, int userId)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Transaction not found.");

        if (transaction.UserId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        await _uow.Transactions.DeleteAsync(transaction);
        await _uow.SaveChangesAsync();
    }

    public async Task<BalanceSummaryResponse> GetSummaryAsync(int userId)
    {
        var transactions = await _uow.Transactions.GetByUserIdAsync(userId);
        var income = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var expense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        return new BalanceSummaryResponse(income, expense, income - expense);
    }

    private static TransactionResponse MapToResponse(Transaction t) => new(
        t.Id, t.Description, t.Amount, t.Type, t.Date,
        t.Category?.Name ?? "", t.Category?.Color ?? "", t.CreatedAt);
}

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<CategoryResponse>> GetAllAsync(int userId)
    {
        var categories = await _uow.Categories.GetByUserIdAsync(userId);
        return categories.Select(c => new CategoryResponse(c.Id, c.Name, c.Color));
    }

    public async Task<CategoryResponse> CreateAsync(int userId, CreateCategoryRequest request)
    {
        var category = new Category { Name = request.Name, Color = request.Color, UserId = userId };
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return new CategoryResponse(category.Id, category.Name, category.Color);
    }

    public async Task<CategoryResponse> UpdateAsync(int id, int userId, UpdateCategoryRequest request)
    {
        var category = await _uow.Categories.GetByIdAndUserIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        category.Name = request.Name;
        category.Color = request.Color;
        await _uow.Categories.UpdateAsync(category);
        await _uow.SaveChangesAsync();
        return new CategoryResponse(category.Id, category.Name, category.Color);
    }

    public async Task DeleteAsync(int id, int userId)
    {
        var category = await _uow.Categories.GetByIdAndUserIdAsync(id, userId)
            ?? throw new KeyNotFoundException("Category not found.");

        await _uow.Categories.DeleteAsync(category);
        await _uow.SaveChangesAsync();
    }
}
