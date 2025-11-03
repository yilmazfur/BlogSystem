using System;
using System.Threading;
using System.Threading.Tasks;
using Blogs.Application.Handlers;
using Blogs.Application.Ports;
using Blogs.Application.Queries;
using Blogs.Domain.Entities;
using Blogs.Domain.Events;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace Blogs.Tests.Application;

/// <summary>
/// Tests for query handlers demonstrating Event Sourcing replay capability.
/// </summary>
public class QueryHandlerTests
{
    [Fact]
    public async Task GetPostByIdQueryHandler_Should_Use_ReadModel_When_Available()
    {
        // Arrange
        var readRepo = new Mock<IPostReadRepository>();
        var replayService = new Mock<IPostEventReplayService>();
        var configSection = new Mock<IConfigurationSection>();
        var configuration = new Mock<IConfiguration>();
        
        // Setup configuration to return true for UseCqrsProjection
        configSection.Setup(x => x.Value).Returns("true");
        configuration.Setup(x => x.GetSection("FeatureFlags:UseCqrsProjection")).Returns(configSection.Object);

        var postId = Guid.NewGuid();
        var readModel = new PostReadModel
        {
            Id = postId,
            AuthorId = Guid.NewGuid(),
            Title = "From Read Model",
            Description = "Description",
            Content = "Content",
            CreatedAt = DateTime.UtcNow
        };
        
        readRepo.Setup(r => r.GetByIdAsync(postId, false))
            .ReturnsAsync(readModel);
        
        var handler = new GetPostByIdQueryHandler(readRepo.Object, replayService.Object, configuration.Object);
        var query = new GetPostByIdQuery { PostId = postId, IncludeAuthor = false };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("From Read Model");
        readRepo.Verify(r => r.GetByIdAsync(postId, false), Times.Once);
        replayService.Verify(s => s.ReplayPostStateAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetPostByIdQueryHandler_Should_Fallback_To_Event_Replay_When_ReadModel_Missing()
    {
        // Arrange
        var readRepo = new Mock<IPostReadRepository>();
        var replayService = new Mock<IPostEventReplayService>();
        var configSection = new Mock<IConfigurationSection>();
        var configuration = new Mock<IConfiguration>();
        
        // Setup configuration to return false for UseCqrsProjection to test event replay fallback
        configSection.Setup(x => x.Value).Returns("false");
        configuration.Setup(x => x.GetSection("FeatureFlags:UseCqrsProjection")).Returns(configSection.Object);

        var postId = Guid.NewGuid();
        var replayedState = new PostState
        {
            Id = postId,
            AuthorId = Guid.NewGuid(),
            Title = "From Event Replay",
            Description = "Replayed Description",
            Content = "Replayed Content",
            CreatedAt = DateTime.UtcNow
        };
        
        readRepo.Setup(r => r.GetByIdAsync(postId, false))
            .ReturnsAsync((PostReadModel?)null);
        
        replayService.Setup(s => s.ReplayPostStateAsync(postId))
            .ReturnsAsync(replayedState);
        
        var handler = new GetPostByIdQueryHandler(readRepo.Object, replayService.Object, configuration.Object);
        var query = new GetPostByIdQuery { PostId = postId, IncludeAuthor = false };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert - State reconstructed from events (TRUE Event Sourcing!)
        result.Should().NotBeNull();
        result!.Title.Should().Be("From Event Replay");
        result.Description.Should().Be("Replayed Description");
        readRepo.Verify(r => r.GetByIdAsync(postId, false), Times.Never);
        replayService.Verify(s => s.ReplayPostStateAsync(postId), Times.Once);
    }

    [Fact]
    public async Task GetPostByIdQueryHandler_Should_Return_Null_When_No_Data_Exists()
    {
        // Arrange
        var readRepo = new Mock<IPostReadRepository>();
        var replayService = new Mock<IPostEventReplayService>();
        var configSection = new Mock<IConfigurationSection>();
        var configuration = new Mock<IConfiguration>();
        
        // Setup configuration to return true for UseCqrsProjection
        configSection.Setup(x => x.Value).Returns("true");
        configuration.Setup(x => x.GetSection("FeatureFlags:UseCqrsProjection")).Returns(configSection.Object);

        var postId = Guid.NewGuid();
        
        readRepo.Setup(r => r.GetByIdAsync(postId, false))
            .ReturnsAsync((PostReadModel?)null);
        
        replayService.Setup(s => s.ReplayPostStateAsync(postId))
            .ReturnsAsync((PostState?)null);
        
        var handler = new GetPostByIdQueryHandler(readRepo.Object, replayService.Object, configuration.Object);
        var query = new GetPostByIdQuery { PostId = postId, IncludeAuthor = false };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
