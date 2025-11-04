using MingCompanyAPI.Contexts.Operations.Domain.Commands;
using MingCompanyAPI.Contexts.Operations.Domain.Exceptions;
using MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;
using MingCompanyAPI.Contexts.Operations.Domain.Repositories;
using MingCompanyAPI.Contexts.Operations.Domain.Services;

namespace MingCompanyAPI.Contexts.Operations.Application.CommandServices;

public class OperationCommandService(
    IOperationRepository operationRepository) : IOperationCommandService
{
    public async Task<Operation> Handle(CreateOperationCommand command)
    {
        // Business Rule: No se pueden registrar operaciones con fecha futura
        if (command.Date.Date > DateTime.UtcNow.Date) throw new FutureDateNotAllowedException(command.Date);

        if (command.Status == OperationStatus.Completed && command.CompletedAt == null)
            throw new CompletedAtRequiredException();

        if (command.Status != OperationStatus.Completed && command.CompletedAt != null)
            throw new CompletedAtNotAllowedException();

        if (command.CompletedAt.HasValue && command.CompletedAt.Value.Date > DateTime.UtcNow.Date)
            throw new InvalidCompletedAtException("CompletedAt cannot be in the future");

        if (command.CompletedAt.HasValue && command.CompletedAt.Value.Date < command.Date.Date)
            throw new InvalidCompletedAtException("CompletedAt cannot be before the operation date");

        var operation = new Operation
        {
            Title = command.Title,
            Type = command.Type,
            Date = command.Date,
            Status = command.Status,
            CompletedAt = command.CompletedAt
        };

        await operationRepository.AddAsync(operation);
        return operation;
    }

    public async Task<bool> Handle(DeleteOperationCommand command)
    {
        var operation = await operationRepository.FindByIdAsync(command.Id);

        if (operation == null) throw new OperationNotFoundException(command.Id);

        // Business Rule: Solo se pueden eliminar operaciones si han sido completadas hace más de 30 días
        if (!operation.CanBeDeleted())
        {
            var reason = !operation.IsCompleted
                ? "Operation is not completed yet"
                : operation.CompletedAt == null
                    ? "Operation has no completion date"
                    : "Operation was completed less than 30 days ago";

            throw new OperationCannotBeDeletedException(command.Id, reason);
        }

        operationRepository.Remove(operation);
        return true;
    }
}