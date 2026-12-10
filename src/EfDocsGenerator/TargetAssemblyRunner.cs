using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;

namespace EfDocsGenerator;

internal static class TargetAssemblyRunner
{
    public static int Run(CliOptions options)
    {
        var toolAssemblyPath = typeof(TargetAssemblyRunner).Assembly.Location;
        var loadContext = new TargetAssemblyLoadContext(options.AssemblyPath!, toolAssemblyPath);

        try
        {
            var workerAssembly = loadContext.LoadFromAssemblyPath(toolAssemblyPath);
            var workerType = workerAssembly.GetType(typeof(GenerationWorker).FullName!, throwOnError: true)!;
            var runMethod = workerType.GetMethod(
                nameof(GenerationWorker.Run),
                BindingFlags.Public | BindingFlags.Static)
                ?? throw new MissingMethodException(workerType.FullName, nameof(GenerationWorker.Run));
            var serializedOptions = JsonSerializer.Serialize(options);
            return (int)runMethod.Invoke(null, [serializedOptions])!;
        }
        catch (TargetInvocationException exception) when (exception.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
        finally
        {
            loadContext.Unload();
        }
    }
}
