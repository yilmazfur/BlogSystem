using System;
using Blogs.Application.Queries;
using Blogs.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Blogs.Tests.Domain;

public class EntitiesTests
{
    public class AuthorTests
    {
        [Fact]
        public void Author_Should_Have_Default_Values()
        {
            // Arrange & Act
            var author = new Author();

            // Assert
            author.Id.Should().BeEmpty();
            author.Name.Should().Be(string.Empty);
            author.Surname.Should().Be(string.Empty);
        }

        [Fact]
        public void Author_Should_Allow_Setting_Properties()
        {
            // Arrange
            var id = Guid.NewGuid();
            var name = "John";
            var surname = "Doe";

            // Act
            var author = new Author
            {
                Id = id,
                Name = name,
                Surname = surname
            };

            // Assert
            author.Id.Should().Be(id);
            author.Name.Should().Be(name);
            author.Surname.Should().Be(surname);
        }
    }

    public class PostReadModelTests
    {
        [Fact]
        public void PostReadModel_Should_Have_Default_Values()
        {
            // Arrange & Act
            var post = new PostReadModel();

            // Assert
            post.Id.Should().BeEmpty();
            post.AuthorId.Should().BeEmpty();
            post.Title.Should().Be(string.Empty);
            post.Description.Should().Be(string.Empty);
            post.Content.Should().Be(string.Empty);
            post.CreatedAt.Should().Be(default);
            post.Author.Should().BeNull();
        }

        [Fact]
        public void PostReadModel_Should_Allow_Setting_Properties()
        {
            // Arrange
            var id = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var title = "Test Title";
            var description = "Test Description";
            var content = "Test Content";
            var createdAt = DateTime.UtcNow;
            var author = new Author { Id = authorId, Name = "John", Surname = "Doe" };

            // Act
            var post = new PostReadModel
            {
                Id = id,
                AuthorId = authorId,
                Title = title,
                Description = description,
                Content = content,
                CreatedAt = createdAt,
                Author = author
            };

            // Assert
            post.Id.Should().Be(id);
            post.AuthorId.Should().Be(authorId);
            post.Title.Should().Be(title);
            post.Description.Should().Be(description);
            post.Content.Should().Be(content);
            post.CreatedAt.Should().Be(createdAt);
            post.Author.Should().Be(author);
        }
    }

    public class PostDtoTests
    {
        [Fact]
        public void PostDto_Should_Have_Default_Values()
        {
            // Arrange & Act
            var postDto = new PostDto();

            // Assert
            postDto.Id.Should().BeEmpty();
            postDto.AuthorId.Should().BeEmpty();
            postDto.Title.Should().Be(string.Empty);
            postDto.Description.Should().Be(string.Empty);
            postDto.Content.Should().Be(string.Empty);
            postDto.CreatedAt.Should().Be(default);
            postDto.Author.Should().BeNull();
        }

        [Fact]
        public void PostDto_Should_Allow_Setting_Properties()
        {
            // Arrange
            var id = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var title = "Test Title";
            var description = "Test Description";
            var content = "Test Content";
            var createdAt = DateTime.UtcNow;
            var authorDto = new AuthorDto { Id = authorId, Name = "John", Surname = "Doe" };

            // Act
            var postDto = new PostDto
            {
                Id = id,
                AuthorId = authorId,
                Title = title,
                Description = description,
                Content = content,
                CreatedAt = createdAt,
                Author = authorDto
            };

            // Assert
            postDto.Id.Should().Be(id);
            postDto.AuthorId.Should().Be(authorId);
            postDto.Title.Should().Be(title);
            postDto.Description.Should().Be(description);
            postDto.Content.Should().Be(content);
            postDto.CreatedAt.Should().Be(createdAt);
            postDto.Author.Should().Be(authorDto);
        }
    }

    public class AuthorDtoTests
    {
        [Fact]
        public void AuthorDto_Should_Have_Default_Values()
        {
            // Arrange & Act
            var authorDto = new AuthorDto();

            // Assert
            authorDto.Id.Should().BeEmpty();
            authorDto.Name.Should().Be(string.Empty);
            authorDto.Surname.Should().Be(string.Empty);
        }

        [Fact]
        public void AuthorDto_Should_Allow_Setting_Properties()
        {
            // Arrange
            var id = Guid.NewGuid();
            var name = "John";
            var surname = "Doe";

            // Act
            var authorDto = new AuthorDto
            {
                Id = id,
                Name = name,
                Surname = surname
            };

            // Assert
            authorDto.Id.Should().Be(id);
            authorDto.Name.Should().Be(name);
            authorDto.Surname.Should().Be(surname);
        }
    }
}