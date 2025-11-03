namespace Blogs.Domain.Events;

/// <summary>
/// Immutable state reconstructed from events using Event Sourcing.
/// This is NOT an aggregate - just a pure data structure.
/// </summary>
public record PostState
{
    public Guid Id { get; init; }
    public Guid AuthorId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    
    /// <summary>
    /// Stateless function to replay events and reconstruct current state.
    /// This is the core of Event Sourcing - rebuilding state from event history.
    /// </summary>
    public static PostState? ReplayEvents(IEnumerable<object> events)
    {
        if (!events.Any())
            return null;
        
        PostState? state = null;
        
        foreach (var @event in events)
        {
            state = Apply(state, @event);
        }
        
        return state;
    }

    /// <summary>
    /// Pure function that applies a single event to produce new state.
    /// Immutable - returns new instance rather than modifying existing.
    /// </summary>
    private static PostState? Apply(PostState? currentState, object @event)
    {
        if (@event is PostCreatedEvent e)
        {
            return new PostState
            {
                Id = e.PostId,
                AuthorId = e.AuthorId,
                Title = e.Title,
                Description = e.Description,
                Content = e.Content,
                CreatedAt = e.OccurredOn
            };
        }

        // Future events can be added here:
        //if (@event is PostUpdatedEvent updated)
        //{
        //    return currentState with 
        //    { 
        //        Title = updated.Title,
        //        Description = updated.Description,
        //        Content = updated.Content
        //    };
        //}

        return currentState;
    }
    
}
