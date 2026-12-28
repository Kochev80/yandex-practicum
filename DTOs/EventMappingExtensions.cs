using yandex_practicum.Models;

namespace yandex_practicum.DTOs;

/// <summary>
/// Маппер для EventDto -> EventEntity
/// </summary>
public static class EventMappingExtensions
{
    /// <summary>
    /// Маппер для EventDto -> EventEntity
    /// </summary>
    /// <param name="sourceEvent">EventDto</param>
    /// <returns>EventEntity</returns>
    /// <exception cref="ArgumentException"></exception>
    public static EventEntity ToEntity(this EventDto sourceEvent)
    {
        ArgumentNullException.ThrowIfNull(sourceEvent);
        return new EventEntity
        {
            Title = sourceEvent.Title ?? throw new ArgumentException("Title не может быть null", nameof(sourceEvent)),
            Description = sourceEvent.Description,
            StartAt = sourceEvent.StartAt ?? throw new ArgumentException("StartAt не может быть null", nameof(sourceEvent)),
            EndAt = sourceEvent.EndAt ?? throw new ArgumentException("EndAt не может быть null", nameof(sourceEvent))
        };
    }
}