using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

namespace EfDocsGenerator;

internal sealed class TargetAssemblyLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _targetResolver;
    private readonly AssemblyDependencyResolver? _toolResolver;
    private readonly IReadOnlyDictionary<string, string> _targetPackageAssemblies;

    public TargetAssemblyLoadContext(string targetAssemblyPath, string toolAssemblyPath)
        : base($"EfDocsGenerator:{Path.GetFileNameWithoutExtension(targetAssemblyPath)}", isCollectible: true)
    {
        _targetResolver = new AssemblyDependencyResolver(targetAssemblyPath);
        _targetPackageAssemblies = ReadPackageAssemblies(targetAssemblyPath);
        _toolResolver = File.Exists(Path.ChangeExtension(toolAssemblyPath, ".deps.json"))
            ? new AssemblyDependencyResolver(toolAssemblyPath)
            : null;
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var assemblyPath = _targetResolver.ResolveAssemblyToPath(assemblyName)
            ?? ResolveTargetPackageAssembly(assemblyName)
            ?? _toolResolver?.ResolveAssemblyToPath(assemblyName);

        return assemblyPath == null ? null : LoadFromAssemblyPath(assemblyPath);
    }

    protected override nint LoadUnmanagedDll(string unmanagedDllName)
    {
        var libraryPath = _targetResolver.ResolveUnmanagedDllToPath(unmanagedDllName)
            ?? _toolResolver?.ResolveUnmanagedDllToPath(unmanagedDllName);

        return libraryPath == null ? nint.Zero : LoadUnmanagedDllFromPath(libraryPath);
    }

    private string? ResolveTargetPackageAssembly(AssemblyName assemblyName)
    {
        return assemblyName.Name != null && _targetPackageAssemblies.TryGetValue(assemblyName.Name, out var path)
            ? path
            : null;
    }

    private static IReadOnlyDictionary<string, string> ReadPackageAssemblies(string targetAssemblyPath)
    {
        var dependencyPath = Path.ChangeExtension(targetAssemblyPath, ".deps.json");
        if (!File.Exists(dependencyPath))
        {
            return new Dictionary<string, string>();
        }

        using var stream = File.OpenRead(dependencyPath);
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (!root.TryGetProperty("runtimeTarget", out var runtimeTarget) ||
            !runtimeTarget.TryGetProperty("name", out var runtimeTargetName) ||
            !root.TryGetProperty("targets", out var targets) ||
            !targets.TryGetProperty(runtimeTargetName.GetString()!, out var target))
        {
            return new Dictionary<string, string>();
        }

        var packageRoot = Environment.GetEnvironmentVariable("NUGET_PACKAGES");
        if (string.IsNullOrWhiteSpace(packageRoot))
        {
            packageRoot = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".nuget",
                "packages");
        }

        var assemblies = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var library in target.EnumerateObject())
        {
            var packageParts = library.Name.Split('/', 2);
            if (packageParts.Length != 2 || !library.Value.TryGetProperty("runtime", out var runtimeAssets))
            {
                continue;
            }

            foreach (var runtimeAsset in runtimeAssets.EnumerateObject())
            {
                var assemblyName = Path.GetFileNameWithoutExtension(runtimeAsset.Name);
                var assemblyPath = Path.Combine(
                    packageRoot,
                    packageParts[0].ToLowerInvariant(),
                    packageParts[1],
                    runtimeAsset.Name.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(assemblyPath))
                {
                    assemblies.TryAdd(assemblyName, assemblyPath);
                }
            }
        }

        return assemblies;
    }
}
