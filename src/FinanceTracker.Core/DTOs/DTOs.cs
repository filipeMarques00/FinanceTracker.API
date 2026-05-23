using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.DTOs;

// Auth
public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Name, string Email);

// Transactions
public record CreateTransactionRequest(
    string Description,
    decimal Amount,
    TransactionType Type,
    DateTime Date,
    int CategoryId);

public record UpdateTransactionRequest(
    string Description,
    decimal Amount,
    TransactionType Type,
    DateTime Date,
    int CategoryId);

public record TransactionResponse(
    int Id,
    string Description,
    decimal Amount,
    TransactionType Type,
    DateTime Date,
    string CategoryName,
    string CategoryColor,
    DateTime CreatedAt);

// Categories
public record CreateCategoryRequest(string Name, string Color);
public record UpdateCategoryRequest(string Name, string Color);
public record CategoryResponse(int Id, string Name, string Color);

// Summary
public record BalanceSummaryResponse(
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Balance);
