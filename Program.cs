using Blogs.Application.Events;
using Blogs.Application.Ports;
using Blogs.Domain.Events;
using Blogs.Infrastructure.EventHandlers;
using Blogs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure SQL Server
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Server=localhost;Database=BlogSystem;Trusted_Connection=True;TrustServerCertificate=True;"));

// Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register Event Store (Event Sourcing - Write Side)
builder.Services.AddScoped<IEventStore, EventStore>();

// Register Event Replay Service (Event Sourcing - State Reconstruction)
builder.Services.AddScoped<IPostEventReplayService, PostEventReplayService>();

// Register Read Repository (CQRS - Read Side)
builder.Services.AddScoped<IPostReadRepository, PostReadRepository>();

// Register Event Handlers (Projections)
builder.Services.AddScoped<IEventHandler<PostCreatedEvent>, PostCreatedEventHandler>();

var app = builder.Build();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BlogDbContext>();

    // Create the database if it doesn't exist
    if (dbContext.Database.EnsureCreated())
    {
        // This block runs only when the database is newly created
        DatabaseSeeder.SeedData(dbContext);
    }
}
app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//}

// Avoid HTTPS redirection in integration tests (Testing environment)
if (!app.Environment.IsEnvironment("Testing") && Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") != "true")
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
