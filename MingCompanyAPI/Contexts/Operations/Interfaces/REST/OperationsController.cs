using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MingCompanyAPI.Contexts.Operations.Domain.Commands;
using MingCompanyAPI.Contexts.Operations.Domain.Exceptions;
using MingCompanyAPI.Contexts.Operations.Domain.Queries;
using MingCompanyAPI.Contexts.Operations.Domain.Services;
using MingCompanyAPI.Contexts.Operations.Interfaces.REST.Resources;
using MingCompanyAPI.Contexts.Operations.Interfaces.REST.Transform;

namespace MingCompanyAPI.Contexts.Operations.Interfaces.REST;

[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class OperationsController(
    IOperationCommandService commandService,
    IOperationQueryService queryService) : ControllerBase
{
    /// <summary>
    ///     GET /api/operations
    ///     Lista todas las operaciones mineras
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OperationResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOperations()
    {
        var query = new GetAllOperationsQuery();
        var operations = await queryService.Handle(query);
        var resources = OperationResourceFromEntityAssembler.ToResourceFromEntity(operations);
        return Ok(resources);
    }

    /// <summary>
    ///     GET /api/operations/{id}
    ///     Obtiene una operación específica por ID
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OperationResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOperationById(int id)
    {
        var query = new GetOperationByIdQuery(id);
        var operation = await queryService.Handle(query);

        if (operation == null)
            return NotFound(new { message = $"Operation with id {id} not found" });

        var resource = OperationResourceFromEntityAssembler.ToResourceFromEntity(operation);
        return Ok(resource);
    }

    /// <summary>
    ///     POST /api/operations
    ///     Crea una nueva operación minera
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(OperationResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOperation([FromBody] CreateOperationResource resource)
    {
        try
        {
            var command = CreateOperationCommandFromResourceAssembler.ToCommandFromResource(resource);
            var operation = await commandService.Handle(command);
            var operationResource = OperationResourceFromEntityAssembler.ToResourceFromEntity(operation);

            return CreatedAtAction(
                nameof(GetOperationById),
                new { id = operation.Id },
                operationResource
            );
        }
        catch (FutureDateNotAllowedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (CompletedAtRequiredException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (CompletedAtNotAllowedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidCompletedAtException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An unexpected error occurred", detail = ex.Message });
        }
    }

    /// <summary>
    ///     DELETE /api/operations/{id}
    ///     Elimina una operación completada hace más de 30 días
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteOperation(int id)
    {
        try
        {
            var command = new DeleteOperationCommand(id);
            await commandService.Handle(command);
            return NoContent();
        }
        catch (OperationNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (OperationCannotBeDeletedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An unexpected error occurred", detail = ex.Message });
        }
    }
}