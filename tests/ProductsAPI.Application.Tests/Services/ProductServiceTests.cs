using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ProductsAPI.Application.DTOs;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Application.Mapping;
using ProductsAPI.Application.Services;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;
using Xunit;

namespace ProductsAPI.Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _uow;
    private readonly Mock<IProductRepository> _productRepo;
    private readonly IMapper _mapper;
    private readonly Mock<ILogger<ProductService>> _logger;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _uow = new Mock<IUnitOfWork>();
        _productRepo = new Mock<IProductRepository>();
        _logger = new Mock<ILogger<ProductService>>();

        var config = new MapperConfiguration(c => c.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _uow.Setup(u => u.Products).Returns(_productRepo.Object);
        _sut = new ProductService(_uow.Object, _mapper, _logger.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsProductDto()
    {
        var product = new Product { Id = 1, ProductName = "Test Product", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = new List<Item>() };
        _productRepo.Setup(r => r.GetByIdWithItemsAsync(1, default)).ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(1);

        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.ProductName.Should().Be("Test Product");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingProduct_ThrowsNotFoundException()
    {
        _productRepo.Setup(r => r.GetByIdWithItemsAsync(99, default)).ReturnsAsync((Product?)null);

        var act = () => _sut.GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ValidData_ReturnsCreatedProduct()
    {
        var dto = new CreateProductDto("New Product");
        _productRepo.Setup(r => r.AddAsync(It.IsAny<Product>(), default)).ReturnsAsync((Product p, CancellationToken _) => p);
        _uow.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.CreateAsync(dto, "testuser");

        result.Should().NotBeNull();
        result.ProductName.Should().Be("New Product");
        result.CreatedBy.Should().Be("testuser");
    }

    [Fact]
    public async Task DeleteAsync_NonExistingProduct_ThrowsNotFoundException()
    {
        _productRepo.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((Product?)null);

        var act = () => _sut.DeleteAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_ReturnsUpdatedProduct()
    {
        var product = new Product { Id = 1, ProductName = "Old Name", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        var dto = new UpdateProductDto("New Name");

        _productRepo.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(product);
        _uow.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.UpdateAsync(1, dto, "modifier");

        result.ProductName.Should().Be("New Name");
        result.ModifiedBy.Should().Be("modifier");
        result.ModifiedOn.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "P1", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = new List<Item>() },
            new() { Id = 2, ProductName = "P2", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = new List<Item>() }
        };
        _productRepo.Setup(r => r.GetAllAsync(1, 10, default)).ReturnsAsync(products);
        _productRepo.Setup(r => r.GetTotalCountAsync(default)).ReturnsAsync(2);

        var result = await _sut.GetAllAsync(1, 10);

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }
}
