using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Shared.Domain.Repositories;

namespace MingCompanyAPI.Contexts.Operations.Domain.Repositories;

public interface IOperationRepository : IBaseRepository<Operation>
{
    // Métodos adicionales específicos si se hubieran necesitado
}