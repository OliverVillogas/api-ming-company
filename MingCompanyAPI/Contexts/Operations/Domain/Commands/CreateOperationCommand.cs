using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;

namespace MingCompanyAPI.Contexts.Operations.Domain.Commands;

public record CreateOperationCommand(
    string Title,
    OperationType Type,
    DateTime Date,
    OperationStatus Status,
    DateTime? CompletedAt
);