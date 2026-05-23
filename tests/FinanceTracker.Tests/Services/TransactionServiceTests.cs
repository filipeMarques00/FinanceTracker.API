using FinanceTracker.Core.DTOs;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces;
using FinanceTracker.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace FinanceTracker.Tests.Services;

public class TransactionServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ITransactionRepository> _transactionRepoMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepoMock = new();
    private readonly TransactionService _sut;

    public TransactionServiceTests()
    {
        _uowMock.Setup(u => u.Transactions).Returns(_transactionRepoMock.Object);
        _uowMock.Setup(u => u.Categories).Returns(_categoryRepoMock.Object);
        _sut = new TransactionService(_uowMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsTransactionsForUser()
    {
        var userId = 1;
        var category = new Category { Id = 1, Name = "Salary", Color = "#00FF00", UserId = userId };
        var transactions = new List<Transaction>
        {
            new() { Id = 1, Description = "Monthly Salary", Amount = 5000, Type = TransactionType.Income, Date = DateTime.Today, UserId = userId, CategoryId = 1, Category = category },
            new() { Id = 2, Description = "Rent", Amount = 1200, Type = TransactionType.Expense, Date = DateTime.Today, UserId = userId, CategoryId = 1, Category = category }
        };

        _transactionRepoMock.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(transactions);

        var result = (await _sut.GetAllAsync(userId)).ToList();

        result.Should().HaveCount(2);
        result[0].Description.Should().Be("Monthly Salary");
        result[1].Amount.Should().Be(1200);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsCorrectBalance()
    {
        var userId = 1;
        var category = new Category { Id = 1, Name = "General", Color = "#000000", UserId = userId };
        var transactions = new List<Transaction>
        {
            new() { Id = 1, Amount = 3000, Type = TransactionType.Income, UserId = userId, Category = category },
            new() { Id = 2, Amount = 1000, Type = TransactionType.Expense, UserId = userId, Category = category },
            new() { Id = 3, Amount = 500, Type = TransactionType.Expense, UserId = userId, Category = category }
        };

        _transactionRepoMock.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(transactions);

        var result = await _sut.GetSummaryAsync(userId);

        result.TotalIncome.Should().Be(3000);
        result.TotalExpense.Should().Be(1500);
        result.Balance.Should().Be(1500);
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryNotFound_ThrowsKeyNotFoundException()
    {
        var userId = 1;
        var request = new CreateTransactionRequest("Test", 100, TransactionType.Expense, DateTime.Today, 99);

        _categoryRepoMock.Setup(r => r.GetByIdAndUserIdAsync(99, userId)).ReturnsAsync((Category?)null);

        var act = async () => await _sut.CreateAsync(userId, request);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ReturnsCreatedTransaction()
    {
        var userId = 1;
        var category = new Category { Id = 1, Name = "Food", Color = "#FF0000", UserId = userId };
        var request = new CreateTransactionRequest("Lunch", 25.50m, TransactionType.Expense, DateTime.Today, 1);

        _categoryRepoMock.Setup(r => r.GetByIdAndUserIdAsync(1, userId)).ReturnsAsync(category);
        _transactionRepoMock.Setup(r => r.AddAsync(It.IsAny<Transaction>()))
            .ReturnsAsync((Transaction t) => t);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _sut.CreateAsync(userId, request);

        result.Description.Should().Be("Lunch");
        result.Amount.Should().Be(25.50m);
        result.CategoryName.Should().Be("Food");
    }

    [Fact]
    public async Task DeleteAsync_WhenTransactionBelongsToOtherUser_ThrowsUnauthorized()
    {
        var transaction = new Transaction { Id = 1, UserId = 999 };
        _transactionRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(transaction);

        var act = async () => await _sut.DeleteAsync(1, userId: 1);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
