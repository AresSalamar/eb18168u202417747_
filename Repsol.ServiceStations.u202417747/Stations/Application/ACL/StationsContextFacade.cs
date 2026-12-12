using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
using Repsol.ServiceStations.u202417747.Stations.Application.EventHandlers;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.ACL;
namespace Repsol.ServiceStations.u202417747.Stations.Application.ACL;

public sealed class StationsContextFacade(IFuelPumpStationRepository repository,
    DispenseStartedEventHandler handler) : IStationsContextFacade
{
    public async Task<string?> CheckAvailabilityAsync(int stationId, CancellationToken cancellationToken)
    {
        var station = await repository.FindByIdAsync(stationId, cancellationToken);
        if (station is null) return "Fuel pump station not found";
        if (station.AvailabilityState == EAvailabilityState.CalibrationDue)
            return "Fuel pump station requires calibration";
        return station.CanAcceptDispense() ? null : "Fuel pump station is busy";
    }

    public Task HandleAsync(DispenseStartedEvent domainEvent, CancellationToken cancellationToken) =>
        handler.Handle(domainEvent, cancellationToken);
}
