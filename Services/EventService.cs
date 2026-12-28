using System.Collections.Concurrent;
using yandex_practicum.Models;

namespace yandex_practicum.Services;

/// <summary>
/// Класс для сервиса событий 
/// </summary>
public class EventService : IEventService
{
    private readonly ConcurrentDictionary<Guid, EventEntity> _storage = new ();
    
    /// <inheritdoc/>
    public EventEntity Add(EventEntity item)
    {
        return _storage.TryAdd(item.Id, item) 
            ? item 
            : throw new InvalidOperationException("Неожиданная коллизия при вставке");
    }

    /// <inheritdoc/>
    public EventEntity? Update(Guid id, EventEntity item)
    {
        while (_storage.TryGetValue(id, out var oldEvent))
        {
            var newEvent = oldEvent with
            {
                Title = item.Title,
                Description = item.Description,
                StartAt = item.StartAt,
                EndAt = item.EndAt,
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
        return _storage.TryRemove(id, out var item);
    }

    /// <inheritdoc/>
    public EventEntity? GetById(Guid id)
    {
        return _storage.GetValueOrDefault(id);
    }

    /// <inheritdoc/>
    public IReadOnlyList<EventEntity> GetAll()
    {
        return _storage.Values.ToList();
    }
}