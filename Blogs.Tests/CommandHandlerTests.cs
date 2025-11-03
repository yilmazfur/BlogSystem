using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Blogs.Application.Commands;
using Blogs.Application.Events;
using Blogs.Application.Handlers;
using Blogs.Application.Ports;
using Blogs.Domain.Events;
using FluentAssertions;
using Moq;
using Xunit;

namespace Blogs.Tests.Application;

public class CommandHandlerTests
{
    public class CreatePostCommandHandlerTests
    {
        [Fact]
        public async Task CreatePostCommandHandler_Should_Save_And_Project()
        {
            // Arrange
            var eventStore = new Mock<IEventStore>();
            var handler = new Mock<IEventHandler<PostCreatedEvent>>();
            
            eventStore.Setup(es => es.SaveEventsAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<object>>()))
                .Returns(Task.CompletedTask);

            var sut = new CreatePostCommandHandler(eventStore.Object, handler.Object);

            // Act
            var id = await sut.Handle(new CreatePostCommand
            {
                AuthorId = Guid.NewGuid(), 
                Title = "t", 
                Description = "d", 
                Content = "c"
            }, CancellationToken.None);

            // Assert
            id.Should().NotBeEmpty();
            eventStore.Verify(es => es.SaveEventsAsync(id, It.IsAny<IEnumerable<object>>()), Times.Once);
            handler.Verify(h => h.Handle(It.IsAny<PostCreatedEvent>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Create_Event_With_Correct_Properties()
        {
            // Arrange
            var eventStore = new Mock<IEventStore>();
            var handler = new Mock<IEventHandler<PostCreatedEvent>>();
            PostCreatedEvent? capturedEvent = null;
            
            eventStore.Setup(es => es.SaveEventsAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<object>>()))
                .Returns(Task.CompletedTask)
                .Callback<Guid, IEnumerable<object>>((id, events) => 
                {
                    capturedEvent = events.OfType<PostCreatedEvent>().FirstOrDefault();
                });

            var sut = new CreatePostCommandHandler(eventStore.Object, handler.Object);
            var command = new CreatePostCommand
            {
                AuthorId = Guid.NewGuid(),
                Title = "Test Title",
                Description = "Test Description",
                Content = "Test Content"
            };

            // Act
            var result = await sut.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeEmpty();
            capturedEvent.Should().NotBeNull();
            capturedEvent!.PostId.Should().Be(result);
            capturedEvent.AuthorId.Should().Be(command.AuthorId);
            capturedEvent.Title.Should().Be(command.Title);
            capturedEvent.Description.Should().Be(command.Description);
            capturedEvent.Content.Should().Be(command.Content);
        }

        [Fact]
        public async Task Handle_Should_Process_PostCreatedEvent()
        {
            // Arrange
            var eventStore = new Mock<IEventStore>();
            var handler = new Mock<IEventHandler<PostCreatedEvent>>();
            PostCreatedEvent? capturedEvent = null;
            
            eventStore.Setup(es => es.SaveEventsAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<object>>()))
                .Returns(Task.CompletedTask);

            handler.Setup(h => h.Handle(It.IsAny<PostCreatedEvent>()))
                .Returns(Task.CompletedTask)
                .Callback<PostCreatedEvent>(e => capturedEvent = e);

            var sut = new CreatePostCommandHandler(eventStore.Object, handler.Object);
            var command = new CreatePostCommand
            {
                AuthorId = Guid.NewGuid(),
                Title = "Test Title",
                Description = "Test Description",
                Content = "Test Content"
            };

            // Act
            await sut.Handle(command, CancellationToken.None);

            // Assert
            capturedEvent.Should().NotBeNull();
            capturedEvent!.AuthorId.Should().Be(command.AuthorId);
            capturedEvent.Title.Should().Be(command.Title);
            capturedEvent.Description.Should().Be(command.Description);
            capturedEvent.Content.Should().Be(command.Content);
        }
    }
}
