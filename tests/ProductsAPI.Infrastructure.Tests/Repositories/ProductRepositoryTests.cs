using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Infrastructure.Data;
using ProductsAPI.Infrastructure.Data.Repositories;
using Xunit;

namespace ProductsAPI.Infrastructure.Tests.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ProductRepository _sut;

    public ProductRepositoryTests()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(opts);
        _sut = new ProductRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ValidProduct_PersistsToDatabase()
    {
        var product = new Product { ProductName = "Test", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        await _sut.AddAsync(product);
        await _context.SaveChangesAsync();

        var retrieved = await _sut.GetByIdAsync(product.Id);
        retrieved.Should().NotBeNull();
        retrieved!.ProductName.Should().Be("Test");
    }

    [Fact]
    public async Task GetAllAsync_WithData_ReturnsPaginatedResults()
    {
        for (int i = 1; i <= 15; i++)
        {
            _context.Products.Add(new Product { ProductName = $"Product {i}", CreatedBy = "admin", CreatedOn = DateTime.UtcNow });
        }
        await _context.SaveChangesAsync();

        var page1 = await _sut.GetAllAsync(1, 10);
        var page2 = await _sut.GetAllAsync(2, 10);

        page1.Should().HaveCount(10);
        page2.Should().HaveCount(5);
    }

    [Fact]
    public async Task DeleteAsync_ExistingProduct_RemovesFromDatabase()
    {
        var product = new Product { ProductName = "To Delete", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        await _sut.AddAsync(product);
        await _context.SaveChangesAsync();

        await _sut.DeleteAsync(product);
        await _context.SaveChangesAsync();

        var result = await _sut.GetByIdAsync(product.Id);
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExistsAsync_ExistingId_ReturnsTrue()
    {
        var product = new Product { ProductName = "Exists", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        await _sut.AddAsync(product);
        await _context.SaveChangesAsync();

        var exists = await _sut.ExistsAsync(product.Id);
        exists.Should().BeTrue();
    }

    public void Dispose() => _context.Dispose();
}
