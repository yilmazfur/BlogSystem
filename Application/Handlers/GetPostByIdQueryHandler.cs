using Blogs.Application.Ports;
using Blogs.Application.Queries;
using Blogs.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Blogs.Application.Handlers;

/// <summary>
/// Query handler with feature toggle for CQRS vs Event Sourcing.
/// Allows switching between read model (fast) and event replay (source of truth).
/// </summary>
public class GetPostByIdQueryHandler : IRequestHandler<GetPostByIdQuery, PostReadModel?>
{
    private readonly IPostReadRepository _readRepository;
    private readonly IPostEventReplayService _eventReplayService;
    private readonly bool _useCqrsProjection;
    
    public GetPostByIdQueryHandler(
        IPostReadRepository readRepository,
        IPostEventReplayService eventReplayService,
        IConfiguration configuration)
    {
        _readRepository = readRepository;
        _eventReplayService = eventReplayService;
        _useCqrsProjection = configuration.GetValue<bool>("FeatureFlags:UseCqrsProjection", true);
    }
    
    public async Task<PostReadModel?> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
    {
        if (_useCqrsProjection)
        {
            // OPTION 1: Read from optimized read model (CQRS - fast path)
            var post = await _readRepository.GetByIdAsync(request.PostId, request.IncludeAuthor);
            
            if (post != null)
            {
                return new PostReadModel
                {
                    Id = post.Id,
                    AuthorId = post.AuthorId,
                    Title = post.Title,
                    Description = post.Description,
                    Content = post.Content,
                    CreatedAt = post.CreatedAt,
                    Author = request.IncludeAuthor && post.Author != null
                        ? new Author
                        {
                            Id = post.Author.Id,
                            Name = post.Author.Name,
                            Surname = post.Author.Surname
                        }
                        : null
                };
            }
            
            return null;
        }
        else
        {
            // OPTION 2: Event Sourcing - replay events to reconstruct state
            var replayedState = await _eventReplayService.ReplayPostStateAsync(request.PostId);
            
            if (replayedState == null)
                return null;
            
            // State reconstructed from events (no read model needed!)
            return new PostReadModel
            {
                Id = replayedState.Id,
                AuthorId = replayedState.AuthorId,
                Title = replayedState.Title,
                Description = replayedState.Description,
                Content = replayedState.Content,
                CreatedAt = replayedState.CreatedAt,
                Author = null // Event store doesn't contain denormalized author data
            };
        }
    }
}
