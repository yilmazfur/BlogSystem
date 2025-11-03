using System;
using Blogs.Application.Commands;
using Blogs.Application.Queries;
using FluentAssertions;
using MediatR;
using Xunit;

namespace Blogs.Tests.Application;

public class CommandsAndQueriesTests
{
    public class CreatePostCommandTests
    {
        [Fact]
        public void CreatePostCommand_Should_Implement_IRequest_Of_Guid()
        {
            // Arrange & Act
            var command = new CreatePostCommand();

            // Assert
            command.Should().BeAssignableTo<IRequest<Guid>>();
        }

        [Fact]
        public void CreatePostCommand_Should_Have_Default_Values()
        {
            // Arrange & Act
            var command = new CreatePostCommand();

            // Assert
            command.AuthorId.Should().BeEmpty();
            command.Title.Should().Be(string.Empty);
            command.Description.Should().Be(string.Empty);
            command.Content.Should().Be(string.Empty);
        }

        [Fact]
        public void CreatePostCommand_Should_Allow_Setting_Properties()
        {
            // Arrange
            var authorId = Guid.NewGuid();
            var title = "Test Title";
            var description = "Test Description";
            var content = "Test Content";

            // Act
            var command = new CreatePostCommand
            {
                AuthorId = authorId,
                Title = title,
                Description = description,
                Content = content
            };

            // Assert
            command.AuthorId.Should().Be(authorId);
            command.Title.Should().Be(title);
            command.Description.Should().Be(description);
            command.Content.Should().Be(content);
        }
    }

    public class GetPostByIdQueryTests
    {
        [Fact]
        public void GetPostByIdQuery_Should_Implement_IRequest_Of_Nullable_PostDto()
        {
            // Arrange & Act
            var query = new GetPostByIdQuery();

            // Assert
            query.Should().BeAssignableTo<IRequest<PostDto?>>();
        }

        [Fact]
        public void GetPostByIdQuery_Should_Have_Default_Values()
        {
            // Arrange & Act
            var query = new GetPostByIdQuery();

            // Assert
            query.PostId.Should().BeEmpty();
            query.IncludeAuthor.Should().BeFalse();
        }

        [Fact]
        public void GetPostByIdQuery_Should_Allow_Setting_Properties()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var includeAuthor = true;

            // Act
            var query = new GetPostByIdQuery
            {
                PostId = postId,
                IncludeAuthor = includeAuthor
            };

            // Assert
            query.PostId.Should().Be(postId);
            query.IncludeAuthor.Should().Be(includeAuthor);
        }
    }
}