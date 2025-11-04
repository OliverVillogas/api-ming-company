using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Operations.Domain.Queries;

namespace MingCompanyAPI.Contexts.Operations.Domain.Services;

public interface IOperationQueryService
{
    Task<IEnumerable<Operation>> Handle(GetAllOperationsQuery query);
    Task<Operation?> Handle(GetOperationByIdQuery query);
}