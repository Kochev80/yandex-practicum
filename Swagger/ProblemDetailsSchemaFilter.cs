using System.Text.Json.Nodes;
using JetBrains.Annotations;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace yandex_practicum.Swagger;

/// <summary>
/// Добавление человекопонятных JSON к сообщениям об ошибках в Swagger
/// </summary>
[UsedImplicitly]
public class ProblemDetailsSchemaFilter : ISchemaFilter
{
    /// <summary>
    /// Переопределение JSON-примеров для ValidationProblemDetails и ProblemDetails  
    /// </summary>
    /// <param name="schema"></param>
    /// <param name="context"></param>
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema concreteSchema)
            return;

        concreteSchema.Examples =
        [
            new JsonObject
            {
                ["summary"] = "Один или несколько ошибок валидации",
                ["value"] = new JsonObject
                {
                    ["type"] = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    ["title"] = "One or more validation errors occurred.",
                    ["status"] = 400,
                    ["errors"] = new JsonObject
                    {
                        ["Title"] = new JsonArray("Название обязательно"),
                        ["StartAt"] = new JsonArray("Дата StartAt обязательна"),
                        ["EndAt"] = new JsonArray("Дата EndAt обязательна")
                    }
                }
            },
            new JsonObject
            {
                ["summary"] = "Запрашиваемый ресурс не найден",
                ["value"] = new JsonObject
                {
                    ["type"] = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                    ["title"] = "Событие не найдено",
                    ["status"] = 404,
                    ["detail"] = "Событие с указанным идентификатором не найдено."
                }
            }
        ];
    }
}