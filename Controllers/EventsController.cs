using Microsoft.AspNetCore.Mvc;
using yandex_practicum.DTOs;
using yandex_practicum.Models;
using yandex_practicum.Services;

namespace yandex_practicum.Controllers;

/// <summary>
/// Контроллер для событий
/// </summary>
/// <param name="eventService"></param>
[ApiController]
[Route("[controller]")]
public class EventsController(IEventService eventService) : ControllerBase
{
    /// <summary>
    /// Получить весь список мероприятий
    /// </summary>
    /// <returns>Массив Event[]</returns>
    /// <response code="200">Массив Event[]</response>
    [HttpGet]
    public ActionResult<IReadOnlyList<Event>> GetAll()
    {
        return Ok(eventService.GetAll());
    }

    /// <summary>
    /// Получить мероприятие по ID
    /// </summary>
    /// <param name="id">ID искомого события</param>
    /// <returns>Найденное событие с <paramref name="id"/> (<see langword="404"/> - не найдено)</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Event), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Event> GetById(Guid id)
    {
        var oneEvent = eventService.GetById(id);
        if (oneEvent == null)
        {
            return NotFoundDetails(id);
        }
        return Ok(oneEvent);
    }
    
    /// <summary>
    /// Создание мероприятия
    /// </summary>
    /// <param name="newEvent">Данные создаваемого события</param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(typeof(Event), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Event> Add(EventDto newEvent)
    {
        var createdEvent = EventFromDto(newEvent);
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEvent.Id },
            eventService.Add(createdEvent)
        );
    }

    /// <summary>
    /// Обновление события
    /// </summary>
    /// <param name="id">ID обновляемого события</param>
    /// <param name="newEvent">Данные обновленного события</param>
    /// <returns></returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Event), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Event> Update(Guid id, EventDto newEvent)
    {
        var updatedEvent = eventService.Update(id, EventFromDto(newEvent));
        if (updatedEvent == null)
        {
            return NotFoundDetails(id);
        }
        return Ok(updatedEvent);
    }

    /// <summary>
    /// Удаление события
    /// </summary>
    /// <param name="id">ID удаляемого события</param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult Delete(Guid id)
    {
        if (!eventService.Delete(id))
        {
            return NotFoundDetails(id);
        }
        return NoContent();
    }

    private ObjectResult NotFoundDetails(Guid id)
    {
        return Problem(
            detail: $"Событие с идентификатором {id} не найдено.",
            statusCode: StatusCodes.Status404NotFound,
            title: "Событие не найдено"
        );
    }

    private Event EventFromDto(EventDto sourceEvent)
    {
        return new Event()
        {
            Title = sourceEvent.Title ?? throw new ArgumentException("Title не может быть null", nameof(sourceEvent)),
            Description = sourceEvent.Description,
            StartAt = sourceEvent.StartAt ?? throw new ArgumentException("StartAt не может быть null", nameof(sourceEvent)),
            EndAt = sourceEvent.EndAt ?? throw new ArgumentException("EndAt не может быть null", nameof(sourceEvent))

        };
    }
}