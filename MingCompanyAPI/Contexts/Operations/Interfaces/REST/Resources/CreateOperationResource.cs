namespace MingCompanyAPI.Contexts.Operations.Interfaces.REST.Resources;

public record CreateOperationResource(
    string Title,
    string Type,
    DateTime Date,
    string Status,
    DateTime? CompletedAt
);