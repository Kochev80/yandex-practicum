using System.ComponentModel.DataAnnotations;

namespace yandex_practicum.Models;

/// <summary>
/// Модель для событий
/// </summary>
public record Event
{
    /// <summary>
    /// ID события, создается 1 раз при создании записи
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid(); 
    
    /// <summary>
    /// Название события (обязательно)
    /// </summary>
    public required string Title { get; init; }
    
    /// <summary>
    /// Описание события
    /// </summary>
    public string? Description { get; init; }
    
    /// <summary>
    /// Дата начала (обязательно)
    /// </summary>
    public required DateTime StartAt { get; init; }
    
    /// <summary>
    /// Дата окончания (обязательно)
    /// </summary>
    public required DateTime EndAt { get; init; }
}