using Blogs.Domain.Entities;
using MediatR;

namespace Blogs.Application.Queries;

public class GetPostByIdQuery : IRequest<PostReadModel?>
{
    public Guid PostId { get; set; }
    public bool IncludeAuthor { get; set; }
}

public class PostDto
{
    public Guid Id { get; set; }
    public Guid AuthorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public AuthorDto? Author { get; set; }
}

public class AuthorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
}
