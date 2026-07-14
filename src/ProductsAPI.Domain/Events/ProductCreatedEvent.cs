namespace ProductsAPI.Domain.Events;

public record ProductCreatedEvent(int ProductId, string ProductName, string CreatedBy, DateTime CreatedOn);
