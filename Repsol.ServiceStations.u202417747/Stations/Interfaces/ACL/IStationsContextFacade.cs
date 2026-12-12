using Repsol.ServiceStations.u202417747.Shared.Domain.Events;
namespace Repsol.ServiceStations.u202417747.Stations.Interfaces.ACL;

public interface IStationsContextFacade
{
    Task<string?> CheckAvailabilityAsync(int stationId, CancellationToken cancellationToken);
    Task HandleAsync(DispenseStartedEvent domainEvent, CancellationToken cancellationToken);
}
