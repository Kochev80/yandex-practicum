using yandex_practicum.Models;

namespace yandex_practicum.Services;

/// <summary>
/// Интерфейс для сервиса событий 
/// </summary>
public interface IEventService
{
    /// <summary>
    /// Создание события
    /// </summary>
    /// <param name="item">Данные создаваемого события</param>
    /// <returns>Созданное событие с присвоенным ID</returns>
    public EventEntity Add(EventEntity item);

    /// <summary>
    /// Обновление события
    /// </summary>
    /// <param name="id">ID обновляемого события</param>
    /// <param name="item">Данные обновленного события</param>
    /// <returns>Обновленное событие с <paramref name="id"/> (<see langword="null"/> - не найдено)</returns>
    public EventEntity? Update(Guid id, EventEntity item);

    /// <summary>
    /// Удаление события
    /// </summary>
    /// <param name="id">ID удаляемого события</param>
    /// <returns><see langword="true"/> - успешно удалено; <see langword="false"/> - нет</returns>
    public bool Delete(Guid id);

    /// <summary>
    /// Получение события по ID
    /// </summary>
    /// <param name="id">ID искомого события</param>
    /// <returns>Найденное событие с <paramref name="id"/> (<see langword="null"/> - не найдено)</returns>
    public EventEntity? GetById(Guid id);
    
    /// <summary>
    /// Получение всех событий
    /// </summary>
    /// <returns>Массив Event[]</returns>
    public IReadOnlyList<EventEntity> GetAll();
}