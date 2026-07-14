namespace ProductsAPI.Domain.Events;

public record ProductUpdatedEvent(int ProductId, string ProductName, string ModifiedBy, DateTime ModifiedOn);
