using Blogs.Application.Ports;
using Blogs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blogs.Infrastructure.Persistence;

public class PostReadRepository : IPostReadRepository
{
    private readonly BlogDbContext _context;
    
    public PostReadRepository(BlogDbContext context)
    {
        _context = context;
    }
    
    public async Task<PostReadModel?> GetByIdAsync(Guid id, bool includeAuthor = false)
    {
        var query = _context.Posts.AsNoTracking().AsQueryable();
        
        if (includeAuthor)
        {
            query = query.Include(p => p.Author);
        }
        
        return await query.FirstOrDefaultAsync(p => p.Id == id);
    }
}
