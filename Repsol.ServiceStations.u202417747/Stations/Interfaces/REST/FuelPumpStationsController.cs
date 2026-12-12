using Microsoft.AspNetCore.Mvc;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Queries;
using Repsol.ServiceStations.u202417747.Stations.Domain.Services;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.REST.Transform;
namespace Repsol.ServiceStations.u202417747.Stations.Interfaces.REST;

[ApiController]
[Route("api/v1/fuel-pump-stations")]
public sealed class FuelPumpStationsController(IFuelPumpStationQueryService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var stations = await service.Handle(new GetAllFuelPumpStationsQuery(), cancellationToken);
        return Ok(stations.Select(FuelPumpStationResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
