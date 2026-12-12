using Microsoft.AspNetCore.Mvc;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.REST.Resources;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Queries;
using Repsol.ServiceStations.u202417747.Stations.Domain.Services;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.REST.Transform;
namespace Repsol.ServiceStations.u202417747.Stations.Interfaces.REST;

[ApiController]
[Route("api/v1/fuel-pump-stations")]
/// <summary>Exposes the station query endpoint.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed class FuelPumpStationsController(IFuelPumpStationQueryService service) : ControllerBase
{
    /// <summary>Returns all registered fuel pump stations and their current availability.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The current station list, without audit fields.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FuelPumpStationResource>), 200)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var stations = await service.Handle(new GetAllFuelPumpStationsQuery(), cancellationToken);
        return Ok(stations.Select(FuelPumpStationResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
