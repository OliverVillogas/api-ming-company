namespace MingCompanyAPI.Contexts.Operations.Interfaces.REST.Resources;

public record OperationResource(
    int Id,
    string Title,
    string Type,
    DateTime Date,
    string Status,
    DateTime CreatedDate,
    DateTime? CompletedAt
);