using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.ACL;
namespace Repsol.ServiceStations.u202417747.Dispensing.Application.ACL;

public sealed class ExternalStationsService(IStationsContextFacade facade)
{
    public Task<string?> CheckAvailabilityAsync(int stationId, CancellationToken cancellationToken) =>
        facade.CheckAvailabilityAsync(stationId, cancellationToken);

    public Task NotifyAsync(DispenseStartedEvent domainEvent, CancellationToken cancellationToken) =>
        facade.HandleAsync(domainEvent, cancellationToken);
}
