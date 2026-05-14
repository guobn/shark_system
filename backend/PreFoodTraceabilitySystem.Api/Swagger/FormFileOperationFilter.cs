using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PreFoodTraceabilitySystem.Api.Swagger;

public sealed class FormFileOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasFormFileParameter = context.ApiDescription.ParameterDescriptions.Any(parameter =>
            parameter.ModelMetadata?.ModelType == typeof(IFormFile));

        if (!hasFormFileParameter)
        {
            return;
        }

        operation.Parameters.Clear();

        var requestBody = new OpenApiRequestBody
        {
            Required = true,
            Content =
            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = new OpenApiSchema
                    {
                        Type = "object",
                        Properties = new Dictionary<string, OpenApiSchema>
                        {
                            ["file"] = new()
                            {
                                Type = "string",
                                Format = "binary"
                            }
                        },
                        Required = new HashSet<string> { "file" }
                    }
                }
            }
        };

        operation.RequestBody = requestBody;
    }
}
