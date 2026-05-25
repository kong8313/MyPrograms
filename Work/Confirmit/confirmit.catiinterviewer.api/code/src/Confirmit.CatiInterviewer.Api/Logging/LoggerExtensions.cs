using Microsoft.AspNetCore.Mvc.Filters;
using Serilog.Context;
using System.Collections.Generic;
using System;
using System.Reflection;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Linq;

public static class LoggerExtensions
{
    public class StructuredLogger<T> : IDisposable
    {
        private readonly ILogger<T> _logger;
        private readonly IDisposable _scope;
        private readonly IDictionary<string, object> _fields;

        public StructuredLogger(ILogger<T> logger, IDisposable scope, IDictionary<string, object> fields)
        {
            _logger = logger;
            _scope = scope;
            _fields = fields;
        }

        public ILogger<T> Logger => _logger;
        public IDictionary<string, object> Fields => _fields;

        public void Dispose()
        {
            _scope?.Dispose();
        }
    }

    public static IDisposable BeginScopeFromContext<T>(this ILogger<T> logger, HttpContext context, Func<IDictionary<string, object>> defaultScope = null)
    {
        if (context == null)
        {
            logger.LogError("HttpContext is null");
        }
        else if (context.Items.TryGetValue("LoggingScope", out var scopeData) && scopeData is IDictionary<string, object> loggingFields)
        {
            return logger.BeginScope(loggingFields);
        }

        var defaultFields = defaultScope?.Invoke() ?? new Dictionary<string, object>();
        return logger.BeginScope(defaultFields);
    }

    public static StructuredLogger<T> BeginScopeWithFields<T>(this ILogger<T> logger, IDictionary<string, object> fields)
    {
        var filteredFields = fields
            .Where(pair => pair.Value != null)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        var scope = logger.BeginScope(filteredFields);

        return new StructuredLogger<T>(logger, scope, filteredFields);
    }

    public static StructuredLogger<T> WithContext<T>(this StructuredLogger<T> structuredLogger, HttpContext context)
    {
        if (context == null)
        {
            structuredLogger.Logger.LogError("HttpContext is null");
        }
        else
        {
            context.Items["LoggingScope"] = structuredLogger.Fields;
        }
        return structuredLogger;
    }
}
