using System;

namespace Confirmit.CatiSupervisor.Api.Common
{
    /// <summary>
    /// Adds OData query parameter documentation to Swagger for endpoints that use ODataQueryOptions
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class SwaggerODataAttribute : Attribute
    {
        // No parameters needed
    }
}
