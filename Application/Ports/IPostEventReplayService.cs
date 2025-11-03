using Blogs.Domain.Events;

namespace Blogs.Application.Ports;

/// <summary>
/// Service for replaying events to reconstruct state (Event Sourcing).
/// Uses stateless functions for state reconstruction.
/// </summary>
public interface IPostEventReplayService
{
    Task<PostState?> ReplayPostStateAsync(Guid postId);
}