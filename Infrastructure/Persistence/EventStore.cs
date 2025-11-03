using Blogs.Application.Ports;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Blogs.Infrastructure.Persistence;

public class EventStore : IEventStore
{
    private readonly BlogDbContext _context;
    
    public EventStore(BlogDbContext context)
    {
        _context = context;
    }
    
    public async Task SaveEventsAsync(Guid aggregateId, IEnumerable<object> events)
    {
        foreach (var @event in events)
        {
            var eventEntry = new EventStoreEntry
            {
                Id = Guid.NewGuid(),
                AggregateId = aggregateId,
                EventType = @event.GetType().AssemblyQualifiedName ?? @event.GetType().FullName ?? @event.GetType().Name,
                EventData = JsonSerializer.Serialize(@event),
                OccurredOn = DateTime.UtcNow
            };
            
            _context.Events.Add(eventEntry);
        }
        
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<object>> GetEventsAsync(Guid aggregateId)
    {
        var eventEntries = await _context.Events
            .Where(e => e.AggregateId == aggregateId)
            .OrderBy(e => e.OccurredOn)
            .ToListAsync();
        
        var events = new List<object>();
        
        foreach (var entry in eventEntries)
        {
            var eventType = Type.GetType(entry.EventType);
            if (eventType != null)
            {
                var @event = JsonSerializer.Deserialize(entry.EventData, eventType);
                if (@event != null)
                {
                    events.Add(@event);
                }
            }
        }
        
        return events;
    }
}
