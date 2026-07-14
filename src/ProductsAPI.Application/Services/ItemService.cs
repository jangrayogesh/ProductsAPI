using AutoMapper;
using Microsoft.Extensions.Logging;
using ProductsAPI.Application.DTOs;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;

namespace ProductsAPI.Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<ItemService> _logger;

    public ItemService(IUnitOfWork uow, IMapper mapper, ILogger<ItemService> logger)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId, CancellationToken ct = default)
    {
        if (!await _uow.Products.ExistsAsync(productId, ct))
            throw new NotFoundException(nameof(Product), productId);

        var items = await _uow.Items.GetByProductIdAsync(productId, ct);
        return _mapper.Map<IEnumerable<ItemDto>>(items);
    }

    public async Task<ItemDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _uow.Items.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Item), id);
        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> CreateAsync(CreateItemDto dto, CancellationToken ct = default)
    {
        if (!await _uow.Products.ExistsAsync(dto.ProductId, ct))
            throw new NotFoundException(nameof(Product), dto.ProductId);

        var item = new Item { ProductId = dto.ProductId, Quantity = dto.Quantity };
        await _uow.Items.AddAsync(item, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Item created: {ItemId} for Product: {ProductId}", item.Id, dto.ProductId);
        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto, CancellationToken ct = default)
    {
        var item = await _uow.Items.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Item), id);

        item.Quantity = dto.Quantity;
        await _uow.Items.UpdateAsync(item, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Item updated: {ItemId}", id);
        return _mapper.Map<ItemDto>(item);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _uow.Items.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Item), id);

        await _uow.Items.DeleteAsync(item, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Item deleted: {ItemId}", id);
    }
}
