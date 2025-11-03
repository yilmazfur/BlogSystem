using Blogs.Application.Commands;
using Blogs.Application.Events;
using Blogs.Application.Ports;
using Blogs.Domain.Events;
using MediatR;

namespace Blogs.Application.Handlers;

public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, Guid>
{
    private readonly IEventStore _eventStore;
    private readonly IEventHandler<PostCreatedEvent> _eventHandler;
    
    public CreatePostCommandHandler(
        IEventStore eventStore,
        IEventHandler<PostCreatedEvent> eventHandler)
    {
        _eventStore = eventStore;
        _eventHandler = eventHandler;
    }
    
    public async Task<Guid> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var postId = Guid.NewGuid();
        
        // Create event directly - no aggregate needed
        var postCreatedEvent = new PostCreatedEvent
        {
            PostId = postId,
            AuthorId = request.AuthorId,
            Title = request.Title,
            Description = request.Description,
            Content = request.Content
        };
        
        // Save event to event store (Event Sourcing - source of truth)
        await _eventStore.SaveEventsAsync(postId, new[] { postCreatedEvent });
        
        // Update read model (CQRS - projection)
        await _eventHandler.Handle(postCreatedEvent);
        
        return postId;
    }
}
