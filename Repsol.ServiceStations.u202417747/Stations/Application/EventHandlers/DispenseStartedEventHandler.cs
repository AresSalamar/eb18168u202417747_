using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
using Cortex.Mediator.Notifications;
namespace Repsol.ServiceStations.u202417747.Stations.Application.EventHandlers;

/// <summary>Updates the station within the transaction that creates a dispense event.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed class DispenseStartedEventHandler(IFuelPumpStationRepository repository) : INotificationHandler<DispenseStartedEvent>
{
    /// <inheritdoc />
    public async Task Handle(DispenseStartedEvent domainEvent, CancellationToken cancellationToken)
    {
        var station = await repository.FindByIdAsync(domainEvent.PumpStationId, cancellationToken)
            ?? throw new InvalidOperationException("Fuel pump station not found");
        station.StartDispense(domainEvent.DispenseId);
    }
}
