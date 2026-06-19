using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace NCLims.BusinessTests;

public static class AssemblyExtensions
{
    public static Stream GetEmbeddedResourceStream
        (this Assembly assembly, string relativeResourcePath)
    {
        if (string.IsNullOrEmpty(relativeResourcePath))
            throw new ArgumentNullException(nameof(relativeResourcePath));

        var resourcePath = string.Format("{0}.{1}",
            Regex.Replace(assembly.ManifestModule.Name, @"\.(exe|dll)$",
                string.Empty, RegexOptions.IgnoreCase), relativeResourcePath);

        var stream = assembly.GetManifestResourceStream(resourcePath);
        if (stream == null)
            throw new ArgumentException($"The specified embedded resource '{resourcePath}' is not found.");
        return stream;
    }

    public static string ResourceTextFileReader(string resourcePath)
    {
        var filePath = resourcePath;
        using var stream = Assembly.GetExecutingAssembly().GetEmbeddedResourceStream(filePath);
        var textReader = new StreamReader(stream);
        var fileContents = textReader.ReadToEnd();
        return fileContents;
    }
}