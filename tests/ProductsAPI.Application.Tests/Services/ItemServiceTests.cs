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

public class ItemServiceTests
{
    private readonly Mock<IUnitOfWork> _uow;
    private readonly Mock<IItemRepository> _itemRepo;
    private readonly Mock<IProductRepository> _productRepo;
    private readonly IMapper _mapper;
    private readonly ItemService _sut;

    public ItemServiceTests()
    {
        _uow = new Mock<IUnitOfWork>();
        _itemRepo = new Mock<IItemRepository>();
        _productRepo = new Mock<IProductRepository>();
        _uow.Setup(u => u.Items).Returns(_itemRepo.Object);
        _uow.Setup(u => u.Products).Returns(_productRepo.Object);

        var config = new MapperConfiguration(c => c.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
        _sut = new ItemService(_uow.Object, _mapper, new Mock<ILogger<ItemService>>().Object);
    }

    [Fact]
    public async Task CreateAsync_ProductNotFound_ThrowsNotFoundException()
    {
        _productRepo.Setup(r => r.ExistsAsync(99, default)).ReturnsAsync(false);

        var act = () => _sut.CreateAsync(new CreateItemDto(99, 5));

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ValidData_ReturnsItemDto()
    {
        _productRepo.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
        _itemRepo.Setup(r => r.AddAsync(It.IsAny<Item>(), default)).ReturnsAsync((Item i, CancellationToken _) => i);
        _uow.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.CreateAsync(new CreateItemDto(1, 10));

        result.ProductId.Should().Be(1);
        result.Quantity.Should().Be(10);
    }
}
