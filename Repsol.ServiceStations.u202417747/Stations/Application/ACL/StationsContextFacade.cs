using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
using Cortex.Mediator;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.ACL;
namespace Repsol.ServiceStations.u202417747.Stations.Application.ACL;

public sealed class StationsContextFacade(IFuelPumpStationRepository repository,
    IMediator mediator) : IStationsContextFacade
{
    public async Task<string?> CheckAvailabilityAsync(int stationId, CancellationToken cancellationToken)
    {
        var station = await repository.FindByIdAsync(stationId, cancellationToken);
        if (station is null) return "Fuel pump station not found";
        if (station.AvailabilityState == EAvailabilityState.CalibrationDue)
            return "Fuel pump station requires calibration";
        return station.CanAcceptDispense() ? null : "Fuel pump station is busy";
    }

    public async Task HandleAsync(DispenseStartedEvent domainEvent, CancellationToken cancellationToken) =>
        await mediator.PublishAsync(domainEvent, cancellationToken);
}
