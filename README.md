# Сервис по работе с мероприятиями.

## Стек: 
- C# / .NET 10
- ASP.NET Core Web API
- Swashbuckle.AspNetCore
- DataAnnotations
- ConcurrentDictionary

## Особенности реализации:
- Хранение данных в памяти приложения
- Жизненный цикл Singleton
- Потокобезопасная коллекция
- Неизменяемые сущности с использованием record
- Разделение DTO и доменной модели
- Единый формат ошибок ProblemDetails

## Запуск: 
 - dotnet restore
 - dotnet build
 - dotnet run 

## Использование (ссылки ниже для стандартного порта 5100):
  - Сваггер доступен по адресу http://localhost:5100/swagger (в окружении Development)
  - Формат дат "2026-12-27T12:00:00"
  - "EndAt" должно быть больше "StartAt"
  - "Description" необязательно

## Примеры запросов:
1. Создание мероприятия -> POST http://localhost:5100/events
   BODY:
   ```json
   {
     "Title": "Встреча",
     "StartAt": "2026-12-27T10:00:00",
     "EndAt": "2026-12-27T12:00:00"
   }
   ```
   RESPONSE:
   ```json
   {
     "id": "69a669b1-9141-4486-a303-70983dd4bfd6",
     "title": "Встреча",
     "description": null,
     "startAt": "2026-12-27T10:00:00",
     "endAt": "2026-12-27T12:00:00"
   }
   ```
2. Редактирование мероприятия по ID -> PUT http://localhost:5100/events/69a669b1-9141-4486-a303-70983dd4bfd6
   BODY:
   ```json
   {
     "Title": "Встреча (отредактированная)",
     "StartAt": "2026-12-27T11:00:00",
     "EndAt": "2026-12-27T12:00:00"
   }
   ```
   RESPONSE:
   ```json
   {
     "id": "69a669b1-9141-4486-a303-70983dd4bfd6",
     "title": "Встреча (отредактированная)",
     "description": null,
     "startAt": "2026-12-27T11:00:00",
     "endAt": "2026-12-27T12:00:00"
   }
   ```
3. Получение мероприятия по ID -> GET http://localhost:5100/events/69a669b1-9141-4486-a303-70983dd4bfd6
   RESPONSE:
   ```json
   {
     "id": "69a669b1-9141-4486-a303-70983dd4bfd6",
     "title": "Встреча (отредактированная)",
     "description": null,
     "startAt": "2026-12-27T11:00:00",
     "endAt": "2026-12-27T12:00:00"
   }
   ```
4. Получение всех мероприятий -> GET http://localhost:5100/events/
   RESPONSE:
   ```json
   [
     {
       "id": "69a669b1-9141-4486-a303-70983dd4bfd6",
       "title": "Встреча (отредактированная)",
       "description": null,
       "startAt": "2026-12-27T11:00:00",
       "endAt": "2026-12-27T12:00:00"
     }
   ]
   ```
5. Удаление мероприятия по ID -> DELETE http://localhost:5100/events/69a669b1-9141-4486-a303-70983dd4bfd6
   RESPONSE: 204 No content
6. Проверка ошибок 404 -> GET http://localhost:5100/events/69a669b1-9141-4486-a303-70983dd4bfd6
   RESPONSE:
   ```json
   {
     "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
     "title": "Событие не найдено",
     "status": 404,
     "detail": "Событие с идентификатором 69a669b1-9141-4486-a303-70983dd4bfd6 не найдено.",
     "traceId": "00-2099df7f3b3cb288bac38c8e8face4e7-9c2710ec891c8de0-00"
   }
   ```
7. Проверка ошибок 400 -> GET http://localhost:5100/events/69a669b1-9141-txxxxx1
   RESPONSE:
   ```json
   {
     "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
     "title": "One or more validation errors occurred.",
     "status": 400,
     "errors": {
       "id": [
         "The value '69a669b1-9141-txxxxx1' is not valid."
       ]
     },
     "traceId": "00-1d932885da57fe8a9fa3195089db51df-0180e6cbc1344d44-00"
   }
   ```