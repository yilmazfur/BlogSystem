using System;
using Blogs.Api.Contracts.Requests;
using Blogs.Api.Controllers;
using FluentAssertions;
using Xunit;

namespace Blogs.Tests.API;

public class RequestModelsTests
{
    public class CreatePostRequestTests
    {
        [Fact]
        public void CreatePostRequest_Should_Have_Default_Values()
        {
            // Arrange & Act
            var request = new CreatePostRequest();

            // Assert
            request.AuthorId.Should().BeEmpty();
            request.Title.Should().Be(string.Empty);
            request.Description.Should().Be(string.Empty);
            request.Content.Should().Be(string.Empty);
        }

        [Fact]
        public void CreatePostRequest_Should_Allow_Setting_Properties()
        {
            // Arrange
            var authorId = Guid.NewGuid();
            var title = "Test Title";
            var description = "Test Description";
            var content = "Test Content";

            // Act
            var request = new CreatePostRequest
            {
                AuthorId = authorId,
                Title = title,
                Description = description,
                Content = content
            };

            // Assert
            request.AuthorId.Should().Be(authorId);
            request.Title.Should().Be(title);
            request.Description.Should().Be(description);
            request.Content.Should().Be(content);
        }
    }

   
}