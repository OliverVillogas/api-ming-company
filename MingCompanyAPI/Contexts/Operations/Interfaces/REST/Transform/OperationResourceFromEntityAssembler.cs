using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Operations.Interfaces.REST.Resources;

namespace MingCompanyAPI.Contexts.Operations.Interfaces.REST.Transform;

public static class OperationResourceFromEntityAssembler
{
    public static OperationResource ToResourceFromEntity(Operation entity)
    {
        return new OperationResource(
            entity.Id,
            entity.Title,
            entity.Type.ToString(),
            entity.Date,
            entity.Status.ToString(),
            entity.CreatedDate,
            entity.CompletedAt
        );
    }

    public static IEnumerable<OperationResource> ToResourceFromEntity(IEnumerable<Operation> entities)
    {
        return entities.Select(ToResourceFromEntity);
    }
}