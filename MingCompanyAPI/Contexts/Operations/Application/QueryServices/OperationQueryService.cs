using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Operations.Domain.Queries;
using MingCompanyAPI.Contexts.Operations.Domain.Repositories;
using MingCompanyAPI.Contexts.Operations.Domain.Services;

namespace MingCompanyAPI.Contexts.Operations.Application.QueryServices;

public class OperationQueryService(IOperationRepository operationRepository) : IOperationQueryService
{
    public async Task<IEnumerable<Operation>> Handle(GetAllOperationsQuery query)
    {
        return await operationRepository.ListAsync();
    }

    public async Task<Operation?> Handle(GetOperationByIdQuery query)
    {
        return await operationRepository.FindByIdAsync(query.Id);
    }
}