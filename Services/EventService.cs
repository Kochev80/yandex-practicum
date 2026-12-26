using System.Collections.Concurrent;
using yandex_practicum.Models;

namespace yandex_practicum.Services;

/// <summary>
/// Класс для сервиса событий 
/// </summary>
public class EventService : IEventService
{
    private readonly ConcurrentDictionary<Guid, Event> _storage = new ();
    
    /// <inheritdoc/>
    public Event Add(Event eventItem)
    {
        return _storage.TryAdd(eventItem.Id, eventItem) 
            ? eventItem 
            : throw new InvalidOperationException("Неожиданная коллизия при вставке");
    }

    /// <inheritdoc/>
    public Event? Update(Guid id, Event eventItem)
    {
        while (_storage.TryGetValue(id, out var oldEvent))
        {
            var newEvent = oldEvent with
            {
                Title = eventItem.Title,
                Description = eventItem.Description,
                StartAt = eventItem.StartAt,
                EndAt = eventItem.EndAt,
            };
            if (_storage.TryUpdate(id, newEvent, oldEvent))
            {
                return newEvent;
            }    
        }
        return null;
    }

    /// <inheritdoc/>
    public bool Delete(Guid id)
    {
        return _storage.TryRemove(id, out var eventItem);
    }

    /// <inheritdoc/>
    public Event? GetById(Guid id)
    {
        return _storage.GetValueOrDefault(id);
    }

    /// <inheritdoc/>
    public IReadOnlyList<Event> GetAll()
    {
        return _storage.Values.ToList();
    }
}