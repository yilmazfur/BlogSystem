using System.Net;
using System.Net.Http.Json;
using Blogs.Api.Contracts.Requests;
using Blogs.Api.Controllers;
using Blogs.Application.Queries;
using FluentAssertions;
using Xunit;

namespace Blogs.Tests.Integration;

public class PostControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PostControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_PostController_Should_Create_Post_And_Return_Location()
    {
        // Arrange
        var request = new CreatePostRequest
        {
            AuthorId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Title = "Integration Title",
            Description = "Integration Description",
            Content = "Integration Content"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/post", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, Guid>>();
        body.Should().NotBeNull();
        body!.Should().ContainKey("id");
        body["id"].Should().NotBeEmpty();
    }

    [Fact]
    public async Task GET_PostController_Should_Return_Post_After_Creation()
    {
        // Arrange: create a post first
        var request = new CreatePostRequest
        {
            AuthorId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Title = "Query Title",
            Description = "Query Description",
            Content = "Query Content"
        };
        var createResponse = await _client.PostAsJsonAsync("/post", request);
        var created = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, Guid>>();
        var id = created!["id"];

        // Give a small delay to ensure the projection has completed
        await Task.Delay(100);

        // Act
        var getResponse = await _client.GetAsync($"/post/{id}?includeAuthor=true");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var post = await getResponse.Content.ReadFromJsonAsync<PostDto>();
        post.Should().NotBeNull();
        post!.Id.Should().Be(id);
        post.Title.Should().Be("Query Title");
        post.Description.Should().Be("Query Description");
        post.Content.Should().Be("Query Content");
        post.Author.Should().NotBeNull();
        post.Author!.Name.Should().Be("John");
        post.Author.Surname.Should().Be("Doe");
    }
}
