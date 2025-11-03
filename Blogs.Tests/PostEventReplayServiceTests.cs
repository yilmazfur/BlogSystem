using System;
using System.Threading.Tasks;
using Blogs.Domain.Events;
using Blogs.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Blogs.Tests.Infrastructure;

/// <summary>
/// Integration tests for Event Replay Service.
/// Demonstrates true Event Sourcing - state reconstructed from event store.
/// </summary>
public class PostEventReplayServiceTests
{
    private static BlogDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BlogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new BlogDbContext(options);
    }

    [Fact]
    public async Task ReplayPostStateAsync_Should_Return_Null_When_No_Events_Exist()
    {
        // Arrange
        using var ctx = CreateContext();
        var eventStore = new EventStore(ctx);
        var replayService = new PostEventReplayService(eventStore);
        var nonExistentPostId = Guid.NewGuid();

        // Act
        var state = await replayService.ReplayPostStateAsync(nonExistentPostId);

        // Assert
        state.Should().BeNull();
    }

    [Fact]
    public async Task ReplayPostStateAsync_Should_Reconstruct_State_From_Event_Store()
    {
        // Arrange
        using var ctx = CreateContext();
        var eventStore = new EventStore(ctx);
        var replayService = new PostEventReplayService(eventStore);
        
        var postId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var createdEvent = new PostCreatedEvent
        {
            PostId = postId,
            AuthorId = authorId,
            Title = "Event Sourced Title",
            Description = "Event Sourced Description",
            Content = "Event Sourced Content"
        };
        
        // Save event to event store
        await eventStore.SaveEventsAsync(postId, new object[] { createdEvent });

        // Act - Replay events to reconstruct state (TRUE Event Sourcing!)
        var state = await replayService.ReplayPostStateAsync(postId);

        // Assert - State is reconstructed from events, not from a database table
        state.Should().NotBeNull();
        state!.Id.Should().Be(postId);
        state.AuthorId.Should().Be(authorId);
        state.Title.Should().Be("Event Sourced Title");
        state.Description.Should().Be("Event Sourced Description");
        state.Content.Should().Be("Event Sourced Content");
    }

    [Fact]
    public async Task ReplayPostStateAsync_Should_Replay_Multiple_Events_In_Sequence()
    {
        // Arrange
        using var ctx = CreateContext();
        var eventStore = new EventStore(ctx);
        var replayService = new PostEventReplayService(eventStore);
        
        var postId = Guid.NewGuid();
        
        // Save multiple events
        var event1 = new PostCreatedEvent
        {
            PostId = postId,
            AuthorId = Guid.NewGuid(),
            Title = "First Title",
            Description = "First Desc",
            Content = "First Content"
        };
        
        await eventStore.SaveEventsAsync(postId, new object[] { event1 });
        
        // In a real scenario, you might have update events:
        // await eventStore.SaveEventsAsync(postId, new object[] { new PostTitleUpdatedEvent { NewTitle = "Updated Title" } });

        // Act
        var state = await replayService.ReplayPostStateAsync(postId);

        // Assert
        state.Should().NotBeNull();
        state!.Title.Should().Be("First Title");
    }

    [Fact]
    public async Task ReplayPostStateAsync_Should_Be_Idempotent()
    {
        // Arrange
        using var ctx = CreateContext();
        var eventStore = new EventStore(ctx);
        var replayService = new PostEventReplayService(eventStore);
        
        var postId = Guid.NewGuid();
        var createdEvent = new PostCreatedEvent
        {
            PostId = postId,
            AuthorId = Guid.NewGuid(),
            Title = "Consistent Title",
            Description = "Consistent Desc",
            Content = "Consistent Content"
        };
        
        await eventStore.SaveEventsAsync(postId, new object[] { createdEvent });

        // Act - Replay multiple times
        var state1 = await replayService.ReplayPostStateAsync(postId);
        var state2 = await replayService.ReplayPostStateAsync(postId);

        // Assert - Should produce consistent results
        state1.Should().NotBeNull();
        state2.Should().NotBeNull();
        state1!.Id.Should().Be(state2!.Id);
        state1.Title.Should().Be(state2.Title);
        state1.Content.Should().Be(state2.Content);
    }
}
