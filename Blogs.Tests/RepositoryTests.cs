using System;
using System.Threading.Tasks;
using Blogs.Domain.Entities;
using Blogs.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Blogs.Tests.Infrastructure;

public class RepositoryTests
{
    public class PostReadRepositoryTests
    {
        private static BlogDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<BlogDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new BlogDbContext(options);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Post_Without_Author_When_IncludeAuthor_Is_False()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var postId = Guid.NewGuid();
            var authorId = Guid.NewGuid();

            var author = new Author
            {
                Id = authorId,
                Name = "John",
                Surname = "Doe"
            };

            var post = new PostReadModel
            {
                Id = postId,
                AuthorId = authorId,
                Title = "Test Title",
                Description = "Test Description",
                Content = "Test Content",
                CreatedAt = DateTime.UtcNow
            };

            context.Authors.Add(author);
            context.Posts.Add(post);
            await context.SaveChangesAsync();

            var repository = new PostReadRepository(context);

            // Act
            var result = await repository.GetByIdAsync(postId, includeAuthor: false);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(postId);
            result.Title.Should().Be("Test Title");
            result.Author.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Post_With_Author_When_IncludeAuthor_Is_True()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var postId = Guid.NewGuid();
            var authorId = Guid.NewGuid();

            var author = new Author
            {
                Id = authorId,
                Name = "John",
                Surname = "Doe"
            };

            var post = new PostReadModel
            {
                Id = postId,
                AuthorId = authorId,
                Title = "Test Title",
                Description = "Test Description",
                Content = "Test Content",
                CreatedAt = DateTime.UtcNow
            };

            context.Authors.Add(author);
            context.Posts.Add(post);
            await context.SaveChangesAsync();

            var repository = new PostReadRepository(context);

            // Act
            var result = await repository.GetByIdAsync(postId, includeAuthor: true);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(postId);
            result.Title.Should().Be("Test Title");
            result.Author.Should().NotBeNull();
            result.Author!.Id.Should().Be(authorId);
            result.Author.Name.Should().Be("John");
            result.Author.Surname.Should().Be("Doe");
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_When_Post_Does_Not_Exist()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var repository = new PostReadRepository(context);
            var nonExistentPostId = Guid.NewGuid();

            // Act
            var result = await repository.GetByIdAsync(nonExistentPostId);

            // Assert
            result.Should().BeNull();
        }
    }
}