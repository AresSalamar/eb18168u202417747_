namespace Repsol.ServiceStations.u202417747.Shared.Domain.Events;

public sealed record DispenseStartedEvent(int PumpStationId, Guid DispenseId, DateTime StartedAt);
