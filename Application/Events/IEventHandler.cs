using Blogs.Domain.Events;

namespace Blogs.Application.Events;

public interface IEventHandler<in TEvent> where TEvent : DomainEvent
{
    Task Handle(TEvent @event);
}
