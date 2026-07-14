using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductsAPI.API.Controllers.V1;
using ProductsAPI.Application.DTOs;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.Interfaces;
using Xunit;

namespace ProductsAPI.API.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _service;
    private readonly Mock<Microsoft.Extensions.Logging.ILogger<ProductsController>> _logger;
    private readonly ProductsController _sut;

    public ProductsControllerTests()
    {
        _service = new Mock<IProductService>();
        _logger = new Mock<Microsoft.Extensions.Logging.ILogger<ProductsController>>();
        _sut = new ProductsController(_service.Object, _logger.Object);

        var user = new System.Security.Claims.ClaimsPrincipal(
            new System.Security.Claims.ClaimsIdentity(
                new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, "testuser") },
                "mock"));
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        var pagedResult = new PagedResultDto<ProductDto>(
            new List<ProductDto>(), 0, 1, 10);
        _service.Setup(s => s.GetAllAsync(1, 10, default)).ReturnsAsync(pagedResult);

        var result = await _sut.GetAll();

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetById_ExistingProduct_ReturnsOk()
    {
        var product = new ProductDto(1, "Test", "admin", DateTime.UtcNow, null, null, new List<ItemDto>());
        _service.Setup(s => s.GetByIdAsync(1, default)).ReturnsAsync(product);

        var result = await _sut.GetById(1);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreated()
    {
        var dto = new CreateProductDto("New Product");
        var product = new ProductDto(1, "New Product", "testuser", DateTime.UtcNow, null, null, new List<ItemDto>());
        _service.Setup(s => s.CreateAsync(dto, "testuser", default)).ReturnsAsync(product);

        var result = await _sut.Create(dto);

        result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task Delete_ExistingProduct_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(1, default)).Returns(Task.CompletedTask);

        var result = await _sut.Delete(1);

        result.Should().BeOfType<NoContentResult>();
    }
}
