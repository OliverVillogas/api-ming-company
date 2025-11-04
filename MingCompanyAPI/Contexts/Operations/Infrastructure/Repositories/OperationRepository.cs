using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Operations.Domain.Repositories;
using MingCompanyAPI.Contexts.Shared.Infrastructure.Repositories;

namespace MingCompanyAPI.Contexts.Operations.Infrastructure.Repositories;

public class OperationRepository : BaseRepository<Operation>, IOperationRepository
{
    private static int _nextId = 1;

    public new async Task AddAsync(Operation entity)
    {
        entity.Id = _nextId++;
        entity.CreatedDate = DateTime.UtcNow;
        await base.AddAsync(entity);
    }
}