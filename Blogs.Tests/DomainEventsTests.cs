using System;
using Blogs.Domain.Events;
using FluentAssertions;
using Xunit;

namespace Blogs.Tests.Domain;

public class DomainEventsTests
{
    public class DomainEventTests
    {
        [Fact]
        public void DomainEvent_Should_Have_Unique_Id()
        {
            // Arrange & Act
            var event1 = new TestDomainEvent();
            var event2 = new TestDomainEvent();

            // Assert
            event1.Id.Should().NotBeEmpty();
            event2.Id.Should().NotBeEmpty();
            event1.Id.Should().NotBe(event2.Id);
        }

        [Fact]
        public void DomainEvent_Should_Have_OccurredOn_Set_To_UtcNow()
        {
            // Arrange
            var beforeCreation = DateTime.UtcNow;

            // Act
            var domainEvent = new TestDomainEvent();
            var afterCreation = DateTime.UtcNow;

            // Assert
            domainEvent.OccurredOn.Should().BeOnOrAfter(beforeCreation);
            domainEvent.OccurredOn.Should().BeOnOrBefore(afterCreation);
        }

        private class TestDomainEvent : DomainEvent
        {
        }
    }

    public class PostCreatedEventTests
    {
        [Fact]
        public void PostCreatedEvent_Should_Inherit_From_DomainEvent()
        {
            // Arrange & Act
            var postCreatedEvent = new PostCreatedEvent();

            // Assert
            postCreatedEvent.Should().BeAssignableTo<DomainEvent>();
            postCreatedEvent.Id.Should().NotBeEmpty();
            postCreatedEvent.OccurredOn.Should().BeOnOrBefore(DateTime.UtcNow);
        }

        [Fact]
        public void PostCreatedEvent_Should_Have_Default_Values()
        {
            // Arrange & Act
            var postCreatedEvent = new PostCreatedEvent();

            // Assert
            postCreatedEvent.PostId.Should().BeEmpty();
            postCreatedEvent.AuthorId.Should().BeEmpty();
            postCreatedEvent.Title.Should().Be(string.Empty);
            postCreatedEvent.Description.Should().Be(string.Empty);
            postCreatedEvent.Content.Should().Be(string.Empty);
        }

        [Fact]
        public void PostCreatedEvent_Should_Allow_Setting_Properties()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var title = "Test Title";
            var description = "Test Description";
            var content = "Test Content";

            // Act
            var postCreatedEvent = new PostCreatedEvent
            {
                PostId = postId,
                AuthorId = authorId,
                Title = title,
                Description = description,
                Content = content
            };

            // Assert
            postCreatedEvent.PostId.Should().Be(postId);
            postCreatedEvent.AuthorId.Should().Be(authorId);
            postCreatedEvent.Title.Should().Be(title);
            postCreatedEvent.Description.Should().Be(description);
            postCreatedEvent.Content.Should().Be(content);
        }
    }
}