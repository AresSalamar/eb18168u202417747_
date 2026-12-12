using Cortex.Mediator.Notifications;
namespace Repsol.ServiceStations.u202417747.Shared.Domain.Events;

/// <summary>Notifies Stations of a newly created dispense event.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed record DispenseStartedEvent(int PumpStationId, Guid DispenseId, DateTime StartedAt) : INotification;
