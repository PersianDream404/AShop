using System;

namespace Infrastructure.Context;

public static class ModuleDbSchema
{
    public static string GetSchemaName(Type contextType)
    {
        var assemblyName = contextType.Assembly.GetName().Name ?? contextType.Namespace ?? "dbo";
        const string persistenceSuffix = ".Persistence";

        if (assemblyName.EndsWith(persistenceSuffix, StringComparison.OrdinalIgnoreCase))
        {
            assemblyName = assemblyName[..^persistenceSuffix.Length];
        }

        const string modulesPrefix = "Modules.";
        if (assemblyName.StartsWith(modulesPrefix, StringComparison.OrdinalIgnoreCase))
        {
            assemblyName = assemblyName[modulesPrefix.Length..];
        }

        return string.IsNullOrWhiteSpace(assemblyName) ? "dbo" : assemblyName;
    }
}
