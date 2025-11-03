using Blogs.Api.Contracts.Requests;
using Blogs.Application.Commands;
using Blogs.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Blogs.Api.Controllers;

[ApiController]
[Route("/post")]
public class PostController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public PostController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        var command = new CreatePostCommand
        {
            AuthorId = request.AuthorId,
            Title = request.Title,
            Description = request.Description,
            Content = request.Content
        };
        
        var postId = await _mediator.Send(command);
        
        return CreatedAtAction(nameof(GetPost), new { id = postId }, new { id = postId });
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPost(Guid id, [FromQuery] bool includeAuthor = false)
    {
        var query = new GetPostByIdQuery
        {
            PostId = id,
            IncludeAuthor = includeAuthor
        };
        
        var post = await _mediator.Send(query);
        
        if (post == null)
            return NotFound();
        
        return Ok(post);
    }
}
