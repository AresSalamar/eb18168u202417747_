using Microsoft.AspNetCore.Mvc;
using Repsol.ServiceStations.u202417747.Shared.Interfaces.REST;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Services;
using Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Resources;
using Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Transform;
namespace Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST;

[ApiController]
[Route("api/v1/fuel-dispense-events")]
public sealed class FuelDispenseEventsController(IFuelDispenseEventCommandService service) : ControllerBase
{
    [HttpPost]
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
