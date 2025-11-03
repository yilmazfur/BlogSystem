using Blogs.Application.Queries;
using Blogs.Domain.Entities;

namespace Blogs.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static void SeedData(BlogDbContext context)
    {
        if (!context.Authors.Any())
        {
            var authors = new List<Author>
            {
                new Author
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "John",
                    Surname = "Doe"
                },
                new Author
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Jane",
                    Surname = "Smith"
                },
                new Author
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Bob",
                    Surname = "Johnson"
                }
            };
            
            context.Authors.AddRange(authors);
            context.SaveChanges();
        }

        if (!context.Posts.Any())
        {
            var posts = new List<PostReadModel>
            {
                new PostReadModel
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    AuthorId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Content = "my content 1 one ",
                    Description = "my description one "
                },
                new PostReadModel
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    AuthorId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Content = "my content two 2",
                    Description = "my description two 2"
                }
            };

            context.Posts.AddRange(posts);
            context.SaveChanges();
        }
    }
}
