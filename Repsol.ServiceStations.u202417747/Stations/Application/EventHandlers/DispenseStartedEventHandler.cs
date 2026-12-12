using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
namespace Repsol.ServiceStations.u202417747.Stations.Application.EventHandlers;

public sealed class DispenseStartedEventHandler(IFuelPumpStationRepository repository)
{
    public async Task Handle(DispenseStartedEvent domainEvent, CancellationToken cancellationToken)
    {
        var station = await repository.FindByIdAsync(domainEvent.PumpStationId, cancellationToken)
            ?? throw new InvalidOperationException("Fuel pump station not found");
        station.StartDispense(domainEvent.DispenseId);
    }
}
