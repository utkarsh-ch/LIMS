using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace NCLims.App.Infrastructure;

public static class JsonSerializerOptionsExtensions
{
    public static JsonSerializerOptions ConfigureForPolymorphism(this JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.PropertyNameCaseInsensitive = true;
        options.WriteIndented = false; // Disable indenting for now
        
        // Enable polymorphic serialization - required for JsonPolymorphic attributes to work
        options.TypeInfoResolver = JsonSerializer.IsReflectionEnabledByDefault 
            ? new DefaultJsonTypeInfoResolver() 
            : JsonTypeInfoResolver.Combine();
            
        options.Converters.Add(new JsonStringEnumConverter());

        return options;
    }
}