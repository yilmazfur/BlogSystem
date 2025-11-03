using System;
using System.Linq;
using System.Threading.Tasks;
using Blogs.Domain.Events;
using Blogs.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Blogs.Tests.Infrastructure;

public class EventStoreTests
{
    private static BlogDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BlogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new BlogDbContext(options);
    }

    [Fact]
    public async Task SaveAndLoadEvents_Should_Work()
    {
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var id = Guid.NewGuid();
        var e1 = new PostCreatedEvent { PostId = id, AuthorId = Guid.NewGuid(), Title = "t", Description = "d", Content = "c" };

        await store.SaveEventsAsync(id, new object[] { e1 });

        var events = await store.GetEventsAsync(id);
        events.Should().HaveCount(1);
        events[0].Should().BeOfType<PostCreatedEvent>();
    }

    [Fact]
    public async Task SaveEventsAsync_Should_Store_Events_With_Correct_Properties()
    {
        // Arrange
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var aggregateId = Guid.NewGuid();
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

        // Act
        await store.SaveEventsAsync(aggregateId, new object[] { createdEvent });

        // Assert
        var eventEntries = await ctx.Events.ToListAsync();
        eventEntries.Should().HaveCount(1);
        
        var entry = eventEntries.First();
        entry.AggregateId.Should().Be(aggregateId);
        entry.EventType.Should().Contain(nameof(PostCreatedEvent));
        entry.EventData.Should().NotBeNullOrEmpty();
        entry.OccurredOn.Should().BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public async Task SaveEventsAsync_Should_Handle_Multiple_Events()
    {
        // Arrange
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var aggregateId = Guid.NewGuid();
        
        var events = new object[]
        {
            new PostCreatedEvent { PostId = aggregateId, AuthorId = Guid.NewGuid(), Title = "Title", Description = "Desc", Content = "Content" },
            new PostCreatedEvent { PostId = aggregateId, AuthorId = Guid.NewGuid(), Title = "Updated Title", Description = "Desc 2", Content = "Content 2" }
        };

        // Act
        await store.SaveEventsAsync(aggregateId, events);

        // Assert
        var eventEntries = await ctx.Events.OrderBy(e => e.OccurredOn).ToListAsync();
        eventEntries.Should().HaveCount(2);
        eventEntries[0].EventType.Should().Contain(nameof(PostCreatedEvent));
        eventEntries[1].EventType.Should().Contain(nameof(PostCreatedEvent));
    }

    [Fact]
    public async Task GetEventsAsync_Should_Return_Empty_List_When_No_Events_Exist()
    {
        // Arrange
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var nonExistentAggregateId = Guid.NewGuid();

        // Act
        var events = await store.GetEventsAsync(nonExistentAggregateId);

        // Assert
        events.Should().BeEmpty();
    }

    [Fact]
    public async Task GetEventsAsync_Should_Return_Events_In_Correct_Order()
    {
        // Arrange
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var aggregateId = Guid.NewGuid();
        
        // Save events with a small delay to ensure different timestamps
        var createdEvent = new PostCreatedEvent { PostId = aggregateId, AuthorId = Guid.NewGuid(), Title = "Original", Description = "Desc", Content = "Content" };
        await store.SaveEventsAsync(aggregateId, new object[] { createdEvent });
        
        await Task.Delay(10); // Small delay to ensure different timestamps
        
        var createdEvent2 = new PostCreatedEvent { PostId = aggregateId, AuthorId = Guid.NewGuid(), Title = "Updated", Description = "Desc2", Content = "Content2" };
        await store.SaveEventsAsync(aggregateId, new object[] { createdEvent2 });

        // Act
        var events = await store.GetEventsAsync(aggregateId);

        // Assert
        events.Should().HaveCount(2);
        events[0].Should().BeOfType<PostCreatedEvent>();
        events[1].Should().BeOfType<PostCreatedEvent>();
        
        var createdEventResult = (PostCreatedEvent)events[0];
        var createdEventResult2 = (PostCreatedEvent)events[1];
        
        createdEventResult.Title.Should().Be("Original");
        createdEventResult2.Title.Should().Be("Updated");
    }

    [Fact]
    public async Task GetEventsAsync_Should_Deserialize_Events_Correctly()
    {
        // Arrange
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var aggregateId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        
        var originalEvent = new PostCreatedEvent 
        { 
            PostId = aggregateId, 
            AuthorId = authorId, 
            Title = "Test Title", 
            Description = "Test Description", 
            Content = "Test Content" 
        };

        await store.SaveEventsAsync(aggregateId, new object[] { originalEvent });

        // Act
        var events = await store.GetEventsAsync(aggregateId);

        // Assert
        events.Should().HaveCount(1);
        var deserializedEvent = events[0].Should().BeOfType<PostCreatedEvent>().Subject;
        deserializedEvent.PostId.Should().Be(aggregateId);
        deserializedEvent.AuthorId.Should().Be(authorId);
        deserializedEvent.Title.Should().Be("Test Title");
        deserializedEvent.Description.Should().Be("Test Description");
        deserializedEvent.Content.Should().Be("Test Content");
    }

    [Fact]
    public async Task SaveEventsAsync_Should_Handle_Empty_Events_Collection()
    {
        // Arrange
        using var ctx = CreateContext();
        var store = new EventStore(ctx);
        var aggregateId = Guid.NewGuid();

        // Act
        await store.SaveEventsAsync(aggregateId, Array.Empty<object>());

        // Assert
        var eventEntries = await ctx.Events.ToListAsync();
        eventEntries.Should().BeEmpty();
    }
}
