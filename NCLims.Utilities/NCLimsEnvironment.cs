using System;

namespace NCLims.Utilities;

public static class NCLimsEnvironment
{
    public static bool HasVariable(string environmentVariableName)
    {
        var variable =  Environment.GetEnvironmentVariable(environmentVariableName);
        return variable != null;
    }

    public static DateTime? GetEnvironmentVariableAsDateTime(string environmentVariableName)
    {
        var variable = Environment.GetEnvironmentVariable(environmentVariableName);
        var a = DateTime.TryParse(variable, out var dateTime);
        if (a)
            return dateTime;
        return null;
    }

    public static bool RunOldCode(string environmentVariableName)
    {
        var dateTime = GetEnvironmentVariableAsDateTime(environmentVariableName);
        if (dateTime == null)
            return false;
        return DateTime.Now <= dateTime;
    }
}