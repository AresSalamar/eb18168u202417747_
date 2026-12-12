using Campus.Api.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace Campus.Api.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}