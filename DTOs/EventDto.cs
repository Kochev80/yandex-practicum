namespace yandex_practicum.DTOs;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// DTO для событий
/// </summary>
public record EventDto : IValidatableObject
{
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