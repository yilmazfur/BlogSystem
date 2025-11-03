using Blogs.Domain.Entities;

namespace Blogs.Application.Ports;

public interface IPostReadRepository
{
    Task<PostReadModel?> GetByIdAsync(Guid id, bool includeAuthor = false);
}