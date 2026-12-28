using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace yandex_practicum.Swagger;
    
public class ProblemDetailsSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema concreteSchema)
            return;

        if (context.Type == typeof(ValidationProblemDetails))
        {
            concreteSchema.Example = new JsonObject
            {
                ["type"] = "https://ietf.org",
                ["title"] = "One or more validation errors occurred.",
                ["status"] = 400,
                ["errors"] = new JsonObject
                {
                    ["Title"] = new JsonArray("Название обязательно")
                }
            };
        }
        else if (context.Type == typeof(ProblemDetails))
        {
            concreteSchema.Example = new JsonObject
            {
                ["type"] = "https://ietf.org",
                ["title"] = "Событие не найдено",
                ["status"] = 404,
                ["detail"] = "Событие с указанным идентификатором не найдено."
            };
        }
    }
}