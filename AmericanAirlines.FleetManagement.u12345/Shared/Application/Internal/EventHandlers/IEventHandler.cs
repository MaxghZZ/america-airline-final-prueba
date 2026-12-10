using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace AmericanAirlines.FleetManagement.u12345.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}