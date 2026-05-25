using Newtonsoft.Json;
using System;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class EnumNumericConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            Type enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return enumType.IsEnum;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                if (Nullable.GetUnderlyingType(objectType) != null)
                    return null;

                throw new JsonSerializationException($"Cannot convert null value to {objectType.Name}.");
            }

            Type enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;

            if (reader.TokenType == JsonToken.String)
            {
                string enumText = reader.Value.ToString();
                if (Enum.TryParse(enumType, enumText, true, out object enumValue))
                    return enumValue;

                throw new JsonSerializationException($"Cannot convert enum {enumText} to {objectType.Name}.");
            }

            if (reader.TokenType == JsonToken.Integer)
            {
                Type underlyingType = Enum.GetUnderlyingType(enumType);

                object convertedValue = Convert.ChangeType(reader.Value, underlyingType);

                if (Enum.IsDefined(enumType, convertedValue))
                    return Enum.ToObject(enumType, convertedValue);

                if (IsValidEnumValue(enumType, convertedValue))
                    return Enum.ToObject(enumType, convertedValue);

                throw new JsonSerializationException($"Undefined enum value {convertedValue} for {enumType.Name}.");
            }

            throw new JsonSerializationException($"Cannot convert {reader.TokenType} to {objectType.Name}.");
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
                writer.WriteNull();
            else
            {
                Type enumType = value.GetType();
                Type underlyingType = Enum.GetUnderlyingType(enumType);

                writer.WriteValue(Convert.ChangeType(value, underlyingType));
            }
        }

        private bool IsValidEnumValue(Type enumType, object value)
        {
            try
            {
                Enum.ToObject(enumType, value);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
