using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;
namespace Repsol.ServiceStations.u202417747.Dispensing.Domain.Repositories;

public interface IFuelDispenseEventRepository
{
    Task AddAsync(FuelDispenseEvent entity, CancellationToken cancellationToken);
    Task<bool> ExistsByDispenseIdAsync(Guid dispenseId, CancellationToken cancellationToken);
}
