using Blogs.Application.Ports;
using Blogs.Domain.Events;

namespace Blogs.Infrastructure.Persistence;

/// <summary>
/// Service that reconstructs state from events using stateless replay functions.
/// This is the core of Event Sourcing - events are the source of truth.
/// </summary>
public class PostEventReplayService : IPostEventReplayService
{
    private readonly IEventStore _eventStore;
    
    public PostEventReplayService(IEventStore eventStore)
    {
        _eventStore = eventStore;
    }
    
    /// <summary>
    /// Replays all events for a post to reconstruct its current state.
    /// This demonstrates true Event Sourcing - state is rebuilt from event history.
    /// </summary>
    public async Task<PostState?> ReplayPostStateAsync(Guid postId)
    {
        // Retrieve event history from event store (source of truth)
        var events = await _eventStore.GetEventsAsync(postId);
        
        if (events.Count == 0)
            return null;
        
        // Use stateless replay function to reconstruct state
        return PostState.ReplayEvents(events);
    }
}
