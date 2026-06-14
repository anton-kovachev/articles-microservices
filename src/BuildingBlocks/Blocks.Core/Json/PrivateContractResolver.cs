using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Reflection;

namespace Blocks.Core.Json;

///Includes private members in JSON (de)serialization.
public class PrivateContractResolver : DefaultContractResolver
{
    protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
    {
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        // Create a map of backing fields by their potential property names
        var backingFieldMap = fields
            .Where(f => f.Name.StartsWith("_") || f.Name.StartsWith("m_"))
            .ToDictionary(f => GetPropertyNameFromBackingField(f.Name), f => f);

        var props = new List<JsonProperty>();

        // Process properties first
        foreach (var property in properties)
        {
            var jsonProperty = base.CreateProperty(property, memberSerialization);

            // Check if this is a read-only property with a backing field
            if (!property.CanWrite && backingFieldMap.TryGetValue(property.Name, out var backingField))
            {
                // Use the backing field for serialization/deserialization
                jsonProperty.Writable = true;
                jsonProperty.Readable = true;
                jsonProperty.ValueProvider = new ReflectionValueProvider(backingField);
            }
            else
            {
                jsonProperty.Writable = true;
                jsonProperty.Readable = true;
            }

            props.Add(jsonProperty);
        }

        // Add fields that don't have corresponding properties
        var propertyNames = new HashSet<string>(properties.Select(p => p.Name));
        foreach (var field in fields)
        {
            var potentialPropertyName = GetPropertyNameFromBackingField(field.Name);
            // Only add fields that don't back a property
            if (!propertyNames.Contains(potentialPropertyName))
            {
                var jsonProperty = base.CreateProperty(field, memberSerialization);
                jsonProperty.Writable = true;
                jsonProperty.Readable = true;
                props.Add(jsonProperty);
            }
        }

        return props;
    }

    private static string GetPropertyNameFromBackingField(string fieldName)
    {
        // Handle common backing field naming conventions
        // _fieldName -> FieldName
        // _FieldName -> FieldName
        // m_fieldName -> FieldName
        // m_FieldName -> FieldName

        if (fieldName.StartsWith("m_"))
        {
            return char.ToUpper(fieldName[2]) + fieldName.Substring(3);
        }

        if (fieldName.StartsWith("_"))
        {
            var withoutUnderscore = fieldName.Substring(1);
            // If it's already PascalCase, return as-is
            if (char.IsUpper(withoutUnderscore[0]))
            {
                return withoutUnderscore;
            }
            // Convert camelCase to PascalCase
            return char.ToUpper(withoutUnderscore[0]) + withoutUnderscore.Substring(1);
        }

        return fieldName;
    }
}