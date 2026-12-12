using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Queries;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Stations.Domain.Services;
namespace Repsol.ServiceStations.u202417747.Stations.Application.QueryServices;

public sealed class FuelPumpStationQueryService(IFuelPumpStationRepository repository) : IFuelPumpStationQueryService
{
    public Task<IReadOnlyList<FuelPumpStation>> Handle(GetAllFuelPumpStationsQuery query, CancellationToken cancellationToken) =>
        repository.ListAsync(cancellationToken);
}
