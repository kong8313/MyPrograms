using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;
using System.Reflection;
using Microsoft.OpenApi;

namespace Confirmit.CatiSupervisor.Api.Common
{
    public class SwaggerODataOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Check if the action has the SwaggerOData attribute
            var attribute = context.MethodInfo.GetCustomAttribute<SwaggerODataAttribute>();
            if (attribute == null) return;

            // Add basic OData query parameters to Swagger
            if (!operation.Parameters.Any(p => p.Name == "$filter"))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "$filter",
                    In = ParameterLocation.Query,
                    Required = false,
                    Schema = new OpenApiSchema { Type = JsonSchemaType.String },
                    Description = "OData filter expression"
                });
            }

            if (!operation.Parameters.Any(p => p.Name == "$orderby"))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "$orderby",
                    In = ParameterLocation.Query,
                    Required = false,
                    Schema = new OpenApiSchema { Type = JsonSchemaType.String },
                    Description = "OData orderby expression"
                });
            }

            if (!operation.Parameters.Any(p => p.Name == "$top"))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "$top",
                    In = ParameterLocation.Query,
                    Required = false,
                    Schema = new OpenApiSchema { Type = JsonSchemaType.Integer },
                    Description = "Maximum number of records to return"
                });
            }

            if (!operation.Parameters.Any(p => p.Name == "$skip"))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "$skip",
                    In = ParameterLocation.Query,
                    Required = false,
                    Schema = new OpenApiSchema { Type = JsonSchemaType.Integer },
                    Description = "Number of records to skip for pagination"
                });
            }
        }
    }

}
