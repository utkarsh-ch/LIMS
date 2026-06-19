using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;
using System;
using System.Reflection;
using System.Linq;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Filters;
using System.Text;

namespace NCLims.App.ClientControllers
{
    [ApiController]
    [Route("api/metadata")]
    public class ApiMetadataController : ControllerBase
    {
        private readonly IApiDescriptionGroupCollectionProvider _apiDescriptionProvider;

        public ApiMetadataController(IApiDescriptionGroupCollectionProvider apiDescriptionProvider)
        {
            _apiDescriptionProvider = apiDescriptionProvider;
        }

        [HttpGet("potency-review")]
        public IActionResult GetFullBulkExportMetadata()
        {
            var tags = new List<string>() { "Potency Review" };
            return Ok(GetApiMetadataForTag(tags));
        }

        [HttpGet("bulk-export")]
        public IActionResult GetBulkExportMetadata()
        {
            var tags = new List<string>() { "Bulk Export", "Analytes" };
            return Ok(GetApiMetadataForTag(tags));
        }

        private List<ApiEndpointInfo> GetApiMetadataForTag(List<string> tagNames)
        {
            var apiMetadata = new List<ApiEndpointInfo>();

            foreach (var apiDescriptionGroup in _apiDescriptionProvider.ApiDescriptionGroups.Items)
            {
                foreach (var apiDescription in apiDescriptionGroup.Items)
                {
                    var controllerActionDescriptor = apiDescription.ActionDescriptor as ControllerActionDescriptor;
                    if (controllerActionDescriptor == null)
                        continue;

                    // Extract SwaggerOperation tags if present
                    var swaggerOperationAttribute = controllerActionDescriptor.MethodInfo
                        .GetCustomAttributes<SwaggerOperationAttribute>(true)
                        .FirstOrDefault();

                    // Check if this API belongs to any of the specified tags
                    var apiTags = swaggerOperationAttribute?.Tags?.ToList() ?? new List<string>();

                    // Continue only if the API has at least one tag that matches our requested tags
                    if (!apiTags.Any(tag => tagNames.Contains(tag)))
                        continue;

                    // This API belongs to the requested tag category, so include it
                    var endpoint = new ApiEndpointInfo
                    {
                        Path = apiDescription.RelativePath,
                        HttpMethod = apiDescription.HttpMethod,
                        Summary = controllerActionDescriptor.DisplayName,
                        Tags = apiTags,
                        Parameters = GetParameters(apiDescription),
                        ResponseType = GetResponseType(apiDescription, controllerActionDescriptor)
                    };

                    // Get other relevant metadata from attributes
                    endpoint.ProducesContentTypes = controllerActionDescriptor.MethodInfo
                        .GetCustomAttributes<ProducesAttribute>(true)
                        .SelectMany(a => a.ContentTypes)
                        .ToList();

                    apiMetadata.Add(endpoint);
                }
            }

            return apiMetadata;
        }

        private List<ApiParameterInfo> GetParameters(ApiDescription apiDescription)
        {
            var parameters = new List<ApiParameterInfo>();

            foreach (var parameterDescription in apiDescription.ParameterDescriptions)
            {
                var parameter = new ApiParameterInfo
                {
                    Name = parameterDescription.Name,
                    Type = parameterDescription.Type?.FullName,
                    Source = parameterDescription.Source?.Id,
                    IsRequired = parameterDescription.IsRequired,
                    DefaultValue = parameterDescription.DefaultValue?.ToString()
                };

                // If it's a complex type, get its properties
                if (parameterDescription.Type != null && !parameterDescription.Type.IsPrimitive &&
                    parameterDescription.Type != typeof(string))
                {
                    parameter.Properties = GetTypeProperties(parameterDescription.Type);
                }

                // Get any example from SwaggerRequestExampleAttribute if present
                var controllerActionDescriptor = apiDescription.ActionDescriptor as ControllerActionDescriptor;
                if (controllerActionDescriptor != null)
                {
                    var parameterInfo = controllerActionDescriptor.MethodInfo.GetParameters()
                        .FirstOrDefault(p => p.Name == parameterDescription.Name);

                    if (parameterInfo != null)
                    {
                        // Try to get any example attributes that might be associated with this parameter
                        var exampleAttributes = parameterInfo.GetCustomAttributes<SwaggerRequestExampleAttribute>(true).ToList();
                        if (exampleAttributes.Any())
                        {
                            parameter.HasExample = true;
                            // Note: We're not actually returning the example data here, just indicating that it exists
                        }
                    }
                }

                parameters.Add(parameter);
            }

            return parameters;
        }

        private ApiResponseTypeInfo GetResponseType(ApiDescription apiDescription, ControllerActionDescriptor controllerActionDescriptor = null)
        {
            if (!apiDescription.SupportedResponseTypes.Any())
                return null;

            var responseType = apiDescription.SupportedResponseTypes.FirstOrDefault(rt => rt.StatusCode == 200)
                             ?? apiDescription.SupportedResponseTypes[0];

            // Create the response type info
            var type = new ApiResponseTypeInfo
            {
                StatusCode = responseType.StatusCode,
                ResponseType = responseType.Type?.FullName,
                IsCollection = IsCollectionType(responseType.Type)
            };

            // Get the controller action descriptor if not provided
            if (controllerActionDescriptor == null)
            {
                controllerActionDescriptor = apiDescription.ActionDescriptor as ControllerActionDescriptor;
            }

            // Get response description if available
            if (controllerActionDescriptor != null)
            {
                // Look for any ResponseDescriptionAttribute for this status code
                var responseDescriptionAttr = controllerActionDescriptor.MethodInfo
                    .GetCustomAttributes<ResponseDescriptionAttribute>(true)
                    .FirstOrDefault(attr => attr.StatusCode == responseType.StatusCode);

                if (responseDescriptionAttr != null)
                {
                    type.Description = responseDescriptionAttr.Description;
                }
            }

            // Check if it's a FileContentResult or similar file return type
            if (responseType.Type != null &&
                (typeof(FileResult).IsAssignableFrom(responseType.Type) ||
                 responseType.Type.FullName.Contains("FileContentResult") ||
                 responseType.Type.FullName.Contains("FileStreamResult") ||
                 responseType.Type.FullName.Contains("PhysicalFileResult")))
            {
                // For file results, provide a simple representation
                type.IsFile = true;
                type.ContentType = apiDescription.ActionDescriptor
                                  .EndpointMetadata
                                  .OfType<ProducesAttribute>()
                                  .SelectMany(p => p.ContentTypes)
                                  .FirstOrDefault() ?? "application/octet-stream";

                type.JsonString = "{ \"fileContent\": \"(binary)\" }";
            }
            else
            {
                // Generate the proper JSON representation for non-file types
                type.JsonString = GenerateTypeJsonWithAnnotations(responseType.Type);
            }

            return type;
        }

        private bool IsCollectionType(Type type)
        {
            if (type == null)
                return false;

            if (type.IsArray)
                return true;

            if (type.IsGenericType)
            {
                return typeof(System.Collections.IEnumerable).IsAssignableFrom(type);
            }

            return false;
        }

        private string GenerateTypeJsonWithAnnotations(Type type)
        {
            if (type == null)
                return "null";

            // Handle collections properly
            if (IsCollectionType(type))
            {
                Type elementType = GetElementType(type);

                // For simple element types
                if (IsSimpleType(elementType))
                {
                    return $"[ {GetTypeValueWithAnnotation(elementType)} ]";
                }
                // For complex element types
                else
                {
                    return $"[ {GenerateTypeJsonWithAnnotations(elementType)} ]";
                }
            }

            // Handle non-collections
            var sb = new StringBuilder();
            sb.Append("{ ");

            var properties = type.GetProperties();
            for (int i = 0; i < properties.Length; i++)
            {
                var prop = properties[i];
                string propName = prop.Name;
                Type propType = prop.PropertyType;

                sb.Append($"\"{propName}\": ");

                // Get description from SwaggerSchema attribute if present
                var swaggerSchemaAttr = prop.GetCustomAttributes(typeof(SwaggerSchemaAttribute), true)
                                           .FirstOrDefault() as SwaggerSchemaAttribute;
                string description = swaggerSchemaAttr?.Description;

                // If property is a simple type
                if (IsSimpleType(propType))
                {
                    sb.Append(GetTypeValueWithAnnotation(propType, description));
                }
                // If property is a collection
                else if (IsCollectionType(propType))
                {
                    Type elementType = GetElementType(propType);

                    // For simple element types
                    if (IsSimpleType(elementType))
                    {
                        string baseValue = $"[ {GetTypeValueWithAnnotation(elementType)} ]";
                        if (!string.IsNullOrEmpty(description))
                        {
                            sb.Append($"[ {GetTypeValueWithAnnotation(elementType)} ] - {description}");
                        }
                        else
                        {
                            sb.Append(baseValue);
                        }
                    }
                    // For complex element types
                    else
                    {
                        string baseValue = $"[ {GenerateTypeJsonWithAnnotations(elementType)} ]";
                        if (!string.IsNullOrEmpty(description))
                        {
                            sb.Append($"{baseValue} - {description}");
                        }
                        else
                        {
                            sb.Append(baseValue);
                        }
                    }
                }
                // If property is a complex type
                else
                {
                    string baseValue = GenerateTypeJsonWithAnnotations(propType);
                    if (!string.IsNullOrEmpty(description))
                    {
                        sb.Append($"{baseValue} - {description}");
                    }
                    else
                    {
                        sb.Append(baseValue);
                    }
                }

                if (i < properties.Length - 1)
                    sb.Append(", ");
            }

            sb.Append(" }");
            return sb.ToString();
        }

        private bool IsSimpleType(Type type)
        {
            // Get the underlying type in case it's nullable
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            return underlyingType.IsPrimitive ||
                   underlyingType == typeof(string) ||
                   underlyingType == typeof(decimal) ||
                   underlyingType == typeof(DateTime) ||
                   underlyingType == typeof(Guid) ||
                   underlyingType.IsEnum;
        }

        private string GetTypeValueWithAnnotation(Type type, string description = null)
        {
            // Check for nullable types
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            string typeAnnotation;

            // Determine the appropriate annotation
            if (underlyingType == typeof(string))
            {
                typeAnnotation = "\"(string)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }

                typeAnnotation += "\"";
            }
            else if (underlyingType == typeof(int) || underlyingType == typeof(long) || underlyingType == typeof(short))
            {
                typeAnnotation = "(int)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }
            }
            else if (underlyingType == typeof(double) || underlyingType == typeof(float) || underlyingType == typeof(decimal))
            {
                typeAnnotation = "(double)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }
            }
            else if (underlyingType == typeof(bool))
            {
                typeAnnotation = "(boolean)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }
            }
            else if (underlyingType == typeof(DateTime))
            {
                typeAnnotation = "\"(timestamp)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }

                typeAnnotation += "\"";
            }
            else if (underlyingType == typeof(Guid))
            {
                typeAnnotation = "\"(guid)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }

                typeAnnotation += "\"";
            }
            else if (underlyingType.IsEnum)
            {
                typeAnnotation = "\"(string)";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }

                typeAnnotation += "\"";
            }
            else
            {
                // For unexpected types
                typeAnnotation = $"\"({underlyingType.Name})";

                // Add description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    typeAnnotation += $" - {description}";
                }

                typeAnnotation += "\"";
            }

            return typeAnnotation;
        }

        private Type GetElementType(Type type)
        {
            if (type.IsArray)
                return type.GetElementType();

            if (type.IsGenericType)
                return type.GetGenericArguments()[0];

            return typeof(object);
        }

        private List<PropertyInfo> GetTypeProperties(Type type)
        {
            var properties = new List<PropertyInfo>();
            // Handle generic collections
            if (type.IsGenericType &&
                typeof(IEnumerable<>).MakeGenericType(type.GetGenericArguments()[0]).IsAssignableFrom(type))
            {
                type = type.GetGenericArguments()[0];
            }
            foreach (var property in type.GetProperties())
            {
                string typeName = GetFriendlyTypeName(property.PropertyType);

                // Get description from SwaggerSchema attribute if present
                var swaggerSchemaAttr = property.GetCustomAttributes(typeof(SwaggerSchemaAttribute), true)
                                             .FirstOrDefault() as SwaggerSchemaAttribute;

                properties.Add(new PropertyInfo
                {
                    Name = property.Name,
                    Type = typeName,
                    IsRequired = property.GetCustomAttributes<RequiredAttribute>().Any(),
                    Description = swaggerSchemaAttr?.Description // Add the description from SwaggerSchema
                });
            }
            return properties;
        }

        private string GetFriendlyTypeName(Type type)
        {
            if (type == typeof(int) || type == typeof(Int32))
                return "Integer";

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
                return "List";

            // For other generic types, you might want to handle them differently
            if (type.IsGenericType)
            {
                var genericTypeName = type.Name;
                // Remove the `1, `2, etc. suffix from generic type names
                int backTickIndex = genericTypeName.IndexOf('`');
                if (backTickIndex > 0)
                    return genericTypeName.Substring(0, backTickIndex);
            }

            return type.Name;
        }

        [HttpGet("all-tags")]
        public IActionResult GetAllSwaggerTags()
        {
            // This method returns all distinct tags used across all API endpoints
            var allTags = new HashSet<string>();

            foreach (var apiDescriptionGroup in _apiDescriptionProvider.ApiDescriptionGroups.Items)
            {
                foreach (var apiDescription in apiDescriptionGroup.Items)
                {
                    var controllerActionDescriptor = apiDescription.ActionDescriptor as ControllerActionDescriptor;
                    if (controllerActionDescriptor == null)
                        continue;

                    // Extract SwaggerOperation tags if present
                    var swaggerOperationAttribute = controllerActionDescriptor.MethodInfo
                        .GetCustomAttributes<SwaggerOperationAttribute>(true)
                        .FirstOrDefault();

                    if (swaggerOperationAttribute?.Tags != null)
                    {
                        foreach (var tag in swaggerOperationAttribute.Tags)
                        {
                            allTags.Add(tag);
                        }
                    }
                }
            }

            return Ok(allTags.ToList());
        }
    }

    // Response model classes
    public class ApiEndpointInfo
    {
        public string Path { get; set; }
        public string HttpMethod { get; set; }
        public string Summary { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public List<string> ProducesContentTypes { get; set; } = new List<string>();
        public List<ApiParameterInfo> Parameters { get; set; } = new List<ApiParameterInfo>();
        public ApiResponseTypeInfo ResponseType { get; set; }
    }

    public class ApiParameterInfo
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Source { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; }
        public bool HasExample { get; set; }
        public List<PropertyInfo> Properties { get; set; } = new List<PropertyInfo>();
    }

    public class ApiResponseTypeInfo
    {
        public int StatusCode { get; set; }
        public string ResponseType { get; set; }
        public bool IsCollection { get; set; }
        public string JsonString { get; set; } // JSON string representation with type annotations
        public bool IsFile { get; set; }
        public string ContentType { get; set; }
        public string Description { get; set; }
    }

    public class PropertyInfo
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsRequired { get; set; }
        public string Description { get; set; }
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class ResponseDescriptionAttribute : Attribute
    {
        public int StatusCode { get; }
        public Type ResponseType { get; }
        public string Description { get; }

        public ResponseDescriptionAttribute(int statusCode, Type responseType, string description)
        {
            StatusCode = statusCode;
            ResponseType = responseType;
            Description = description;
        }

        public ResponseDescriptionAttribute(int statusCode, string description)
        {
            StatusCode = statusCode;
            Description = description;
        }
    }
}