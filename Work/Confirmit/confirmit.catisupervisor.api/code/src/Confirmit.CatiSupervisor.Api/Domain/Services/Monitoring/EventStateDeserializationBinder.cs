using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;

public class EventStateDeserializationBinder : ISerializationBinder
{
    private const string RootNamespace = "Confirmit.CATI.Monitoring.Common.StateData";

    private static readonly Dictionary<string, Type> Cache = new();

    public Type BindToType(string assemblyName, string typeName)
    {
        if (!typeName.StartsWith(RootNamespace))
            throw new JsonSerializationException("Invalid type");

        if (Cache.TryGetValue(typeName, out var cached))
            return cached;

        var type = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == typeName);

        if (type == null)
            throw new JsonSerializationException($"Type not found: {typeName}");

        Cache[typeName] = type;
        return type;
    }

    public void BindToName(Type serializedType, out string assemblyName, out string typeName)
    {
        throw new NotSupportedException();
    }
}