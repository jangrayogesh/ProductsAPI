using AutoMapper;
using Microsoft.Extensions.Logging;
using ProductsAPI.Application.DTOs;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;

namespace ProductsAPI.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork uow, IMapper mapper, ILogger<ProductService> logger)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResultDto<ProductDto>> GetAllAsync(int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var products = await _uow.Products.GetAllAsync(pageNumber, pageSize, ct);
        var total = await _uow.Products.GetTotalCountAsync(ct);
        var dtos = _mapper.Map<IEnumerable<ProductDto>>(products);
        return new PagedResultDto<ProductDto>(dtos, total, pageNumber, pageSize);
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdWithItemsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string createdBy, CancellationToken ct = default)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _uow.Products.AddAsync(product, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Product created: {ProductId} by {CreatedBy}", product.Id, createdBy);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string modifiedBy, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        product.ProductName = dto.ProductName;
        product.ModifiedBy = modifiedBy;
        product.ModifiedOn = DateTime.UtcNow;

        await _uow.Products.UpdateAsync(product, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Product updated: {ProductId} by {ModifiedBy}", id, modifiedBy);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        await _uow.Products.DeleteAsync(product, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Product deleted: {ProductId}", id);
    }
}
