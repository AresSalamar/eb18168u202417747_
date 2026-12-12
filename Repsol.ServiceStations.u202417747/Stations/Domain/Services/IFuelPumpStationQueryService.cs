using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Queries;
namespace Repsol.ServiceStations.u202417747.Stations.Domain.Services;

public interface IFuelPumpStationQueryService
{
    Task<IReadOnlyList<FuelPumpStation>> Handle(GetAllFuelPumpStationsQuery query, CancellationToken cancellationToken);
}
