using Repsol.ServiceStations.u202417747.Shared.Domain.Model;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;
namespace Repsol.ServiceStations.u202417747.Dispensing.Domain.Services;

public interface IFuelDispenseEventCommandService
{
    Task<Result<FuelDispenseEvent>> Handle(CreateFuelDispenseEventCommand command, CancellationToken cancellationToken);
}
