using MingCompanyAPI.Contexts.Operations.Domain.Commands;
using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;

namespace MingCompanyAPI.Contexts.Operations.Domain.Services;

public interface IOperationCommandService
{
    Task<Operation> Handle(CreateOperationCommand command);
    Task<bool> Handle(DeleteOperationCommand command);
}