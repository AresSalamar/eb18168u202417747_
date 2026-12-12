using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
namespace Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;

public interface IFuelPumpStationRepository
{
    Task<IReadOnlyList<FuelPumpStation>> ListAsync(CancellationToken cancellationToken);
    Task<FuelPumpStation?> FindByIdAsync(int id, CancellationToken cancellationToken);
}
