using Microsoft.AspNetCore.Mvc;
using Repsol.ServiceStations.u202417747.Shared.Interfaces.REST;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Services;
using Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Resources;
using Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Transform;
namespace Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST;

[ApiController]
[Route("api/v1/fuel-dispense-events")]
/// <summary>Exposes the fuel dispense creation endpoint.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed class FuelDispenseEventsController(IFuelDispenseEventCommandService service) : ControllerBase
{
    /// <summary>Registers a fuel dispense event for an operational station.</summary>
    /// <param name="resource">Fuel dispense details; timestamps use yyyy-MM-dd HH:mm:ss UTC.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The created event and its calculated total.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(FuelDispenseEventResource), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> Create([FromBody] CreateFuelDispenseEventResource resource, CancellationToken cancellationToken)
    {
        CreateFuelDispenseEventCommand command;
        try { command = CreateFuelDispenseEventCommandFromResourceAssembler.ToCommandFromResource(resource); }
        catch (ArgumentException exception) { return BadRequest(new { message = ResponseMessages.Localize(exception.Message) }); }
        var result = await service.Handle(command, cancellationToken);
        if (!result.IsSuccess) return BadRequest(new { message = ResponseMessages.Localize(result.Error!) });
        return StatusCode(201, FuelDispenseEventResourceFromEntityAssembler.ToResourceFromEntity(result.Value!));
    }
}
