using FinanceTracker.Core.DTOs;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces;
using FinanceTracker.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace FinanceTracker.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepoMock = new();
    private readonly CategoryService _sut;

    public CategoryServiceTests()
    {
        _uowMock.Setup(u => u.Categories).Returns(_categoryRepoMock.Object);
        _sut = new CategoryService(_uowMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyUserCategories()
    {
        var userId = 1;
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Food", Color = "#FF0000", UserId = userId },
            new() { Id = 2, Name = "Transport", Color = "#0000FF", UserId = userId }
        };

        _categoryRepoMock.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(categories);

        var result = (await _sut.GetAllAsync(userId)).ToList();

        result.Should().HaveCount(2);
        result.Should().AllSatisfy(c => c.Name.Should().NotBeNullOrEmpty());
    }

    [Fact]
    public async Task CreateAsync_ReturnsCreatedCategory()
    {
        var userId = 1;
        var request = new CreateCategoryRequest("Entertainment", "#8B00FF");

        _categoryRepoMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => c);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _sut.CreateAsync(userId, request);

        result.Name.Should().Be("Entertainment");
        result.Color.Should().Be("#8B00FF");
    }

    [Fact]
    public async Task DeleteAsync_WhenCategoryNotFound_ThrowsKeyNotFoundException()
    {
        _categoryRepoMock.Setup(r => r.GetByIdAndUserIdAsync(99, 1)).ReturnsAsync((Category?)null);

        var act = async () => await _sut.DeleteAsync(99, 1);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
