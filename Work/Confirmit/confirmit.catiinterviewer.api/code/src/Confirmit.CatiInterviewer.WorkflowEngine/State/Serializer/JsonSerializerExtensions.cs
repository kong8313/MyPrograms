using System;
using System.Text.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State.Serializer
{
    public static class JsonSerializerExtensions
    {
        public static T GetEnumProperty<T>(this JsonElement element, string propertyName) where T : struct
        {
            var stringType = element.GetProperty(@"type").GetString().ToCharArray();
            if (stringType.Length > 0)
            {
                stringType[0] = char.ToUpper(stringType[0]);
            }

            return Enum.Parse<T>(new string(stringType));
        }
    }
}
