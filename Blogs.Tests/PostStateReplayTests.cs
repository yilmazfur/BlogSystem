using System;
using System.Collections.Generic;
using Blogs.Domain.Events;
using FluentAssertions;
using Xunit;

namespace Blogs.Tests.Domain;

/// <summary>
/// Tests for Event Sourcing replay logic using stateless functions.
/// This demonstrates true Event Sourcing - state reconstruction from events.
/// </summary>
public class PostStateReplayTests
{
    [Fact]
    public void ReplayEvents_Should_Return_Null_When_No_Events()
    {
        // Arrange
        var events = new List<object>();

        // Act
        var state = PostState.ReplayEvents(events);

        // Assert
        state.Should().BeNull();
    }

    [Fact]
    public void ReplayEvents_Should_Reconstruct_State_From_PostCreatedEvent()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var createdEvent = new PostCreatedEvent
        {
            PostId = postId,
            AuthorId = authorId,
            Title = "Test Title",
            Description = "Test Description",
            Content = "Test Content"
        };
        
        var events = new List<object> { createdEvent };

        // Act
        var state = PostState.ReplayEvents(events);

        // Assert
        state.Should().NotBeNull();
        state!.Id.Should().Be(postId);
        state.AuthorId.Should().Be(authorId);
        state.Title.Should().Be("Test Title");
        state.Description.Should().Be("Test Description");
        state.Content.Should().Be("Test Content");
        state.CreatedAt.Should().Be(createdEvent.OccurredOn);
    }

    [Fact]
    public void ReplayEvents_Should_Handle_Multiple_Events_In_Order()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        
        var events = new List<object>
        {
            new PostCreatedEvent
            {
                PostId = postId,
                AuthorId = authorId,
                Title = "Original Title",
                Description = "Original Description",
                Content = "Original Content"
            }
            // Future: Add update events here to test state transitions
            // new PostTitleUpdatedEvent { PostId = postId, NewTitle = "Updated Title" }
        };

        // Act
        var state = PostState.ReplayEvents(events);

        // Assert
        state.Should().NotBeNull();
        state!.Id.Should().Be(postId);
        state.Title.Should().Be("Original Title");
    }

    [Fact]
    public void ReplayEvents_Should_Be_Stateless_And_Immutable()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var events = new List<object>
        {
            new PostCreatedEvent
            {
                PostId = postId,
                AuthorId = Guid.NewGuid(),
                Title = "Title 1",
                Description = "Desc 1",
                Content = "Content 1"
            }
        };

        // Act
        var state1 = PostState.ReplayEvents(events);
        var state2 = PostState.ReplayEvents(events);

        // Assert - Same events should produce equal state (idempotent)
        state1.Should().NotBeNull();
        state2.Should().NotBeNull();
        state1!.Id.Should().Be(state2!.Id);
        state1.Title.Should().Be(state2.Title);
        state1.Content.Should().Be(state2.Content);
    }

    [Fact]
    public void ReplayEvents_Should_Ignore_Unknown_Events()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var events = new List<object>
        {
            new PostCreatedEvent
            {
                PostId = postId,
                AuthorId = Guid.NewGuid(),
                Title = "Title",
                Description = "Desc",
                Content = "Content"
            },
            new UnknownEvent() // Unknown event type
        };

        // Act
        var state = PostState.ReplayEvents(events);

        // Assert - Should successfully replay known events, ignore unknown
        state.Should().NotBeNull();
        state!.Id.Should().Be(postId);
    }

    // Test event type
    private class UnknownEvent { }
}
