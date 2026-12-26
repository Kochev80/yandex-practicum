using System.ComponentModel.DataAnnotations;

namespace yandex_practicum.Models;

/// <summary>
/// Модель для событий
/// </summary>
public record Event : IValidatableObject
{
    /// <summary>
    /// ID события, создается 1 раз при создании записи
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid(); 
    
    /// <summary>
    /// Название события (обязательно)
    /// </summary>
    [Required(ErrorMessage = "Название обязательно")]
    public string? Title { get; init; }
    
    /// <summary>
    /// Описание события
    /// </summary>
    public string? Description { get; init; }
    
    /// <summary>
    /// Дата начала (обязательно)
    /// </summary>
    [Required(ErrorMessage = "Дата StartAt обязательна")]
    public DateTime? StartAt { get; init; }
    
    /// <summary>
    /// Дата окончания (обязательно)
    /// </summary>
    [Required(ErrorMessage = "Дата EndAt обязательна")]
    public DateTime? EndAt { get; init; }
    
    /// <inheritdoc/>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartAt >= EndAt)
        {
            yield return new ValidationResult(
                "Дата StartAt должна быть строго меньше EndAt",
                [nameof(StartAt), nameof(EndAt)]
            );
        }
    }
}