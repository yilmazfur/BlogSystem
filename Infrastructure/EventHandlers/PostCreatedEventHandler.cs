using Blogs.Application.Events;
using Blogs.Domain.Entities;
using Blogs.Domain.Events;
using Blogs.Infrastructure.Persistence;

namespace Blogs.Infrastructure.EventHandlers;

public class PostCreatedEventHandler : IEventHandler<PostCreatedEvent>
{
    private readonly BlogDbContext _context;
    
    public PostCreatedEventHandler(BlogDbContext context)
    {
        _context = context;
    }
    
    public async Task Handle(PostCreatedEvent @event)
    {
        var postReadModel = new PostReadModel
        {
            Id = @event.PostId,
            AuthorId = @event.AuthorId,
            Title = @event.Title,
            Description = @event.Description,
            Content = @event.Content,
            CreatedAt = @event.OccurredOn
        };
        
        _context.Posts.Add(postReadModel);
        await _context.SaveChangesAsync();
    }
}