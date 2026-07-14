namespace ProductsAPI.Domain.Events;

public record ProductDeletedEvent(int ProductId, DateTime DeletedOn);
