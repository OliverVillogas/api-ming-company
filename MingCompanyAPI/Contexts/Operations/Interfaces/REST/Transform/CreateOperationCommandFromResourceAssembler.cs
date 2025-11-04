using MingCompanyAPI.Contexts.Operations.Domain.Commands;
using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Operations.Interfaces.REST.Resources;

namespace MingCompanyAPI.Contexts.Operations.Interfaces.REST.Transform;

public static class CreateOperationCommandFromResourceAssembler
{
    public static CreateOperationCommand ToCommandFromResource(CreateOperationResource resource)
    {
        var operationType = Enum.Parse<OperationType>(resource.Type, true);
        var operationStatus = Enum.Parse<OperationStatus>(resource.Status, true);

        return new CreateOperationCommand(
            resource.Title,
            operationType,
            resource.Date,
            operationStatus,
            resource.CompletedAt
        );
    }
}