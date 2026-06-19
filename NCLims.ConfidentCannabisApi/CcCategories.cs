using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace NCLims.ConfidentCannabisApi;

public class CcCategories
{
    [JsonPropertyName("cannabinoids")] public CcCategory Cannabinoids { get; set; }
    [JsonPropertyName("foreign_matter")] public CcCategory ForeignMatter { get; set; }
    [JsonPropertyName("homogeneity")] public CcCategory Homogeneity { get; set; }
    [JsonPropertyName("microbials")] public CcCategory Microbials { get; set; }
    [JsonPropertyName("metals")] public CcCategory Metals { get; set; }
    [JsonPropertyName("moisture")] public CcCategory Moisture { get; set; }
    [JsonPropertyName("mycotoxins")] public CcCategory Mycotoxins { get; set; }
    [JsonPropertyName("pesticides")] public CcCategory Pesticides { get; set; }
    [JsonPropertyName("solvents")] public CcCategory Solvents { get; set; }
    [JsonPropertyName("terpenes")] public CcCategory Terpenes { get; set; }
    [JsonPropertyName("water_activity")] public CcCategory WaterActivity { get; set; }
    [JsonPropertyName("general")] public CcCategory General { get; set; }
    [JsonPropertyName("miscellaneous")] public CcCategory Miscellaneous { get; set; }


    [JsonIgnore]
    public string ContentAsJson
    {
        get
        {
            var jsonSerializerOptions = new JsonSerializerOptions
            {
                AllowTrailingCommas = false,
                PropertyNameCaseInsensitive = true,
                IgnoreNullValues = true
            };

            var testResult = new CcTestResults {Categories = this};

            var content = JsonSerializer.Serialize(testResult, jsonSerializerOptions);

            return content;
        }
    }
}

public static class CcCategoriesExtension
{
    public static object GetPropertyValue(this object obj, string propName)
    {
        return obj.GetType().GetProperty(propName)?.GetValue(obj, null);
    }
    public static void SetPropertyValue(this object obj, string propName, object value)
    {
        obj.GetType().GetProperty(propName)?.SetValue(obj, value, null);
    }
}

public class CcCategory
{
    [JsonPropertyName("compounds")] public List<CcCompoundTestResult> Compounds { get; set; } = new List<CcCompoundTestResult>();
    [JsonPropertyName("info_fields")] public CcInfoFields InfoFields { get; set; } = new CcInfoFields();
}