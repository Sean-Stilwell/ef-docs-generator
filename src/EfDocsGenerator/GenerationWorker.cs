using System.Runtime.Loader;
using System.Text.Json;

namespace EfDocsGenerator;

internal static class GenerationWorker
{
    public static int Run(string serializedOptions)
    {
        var options = JsonSerializer.Deserialize<CliOptions>(serializedOptions)
            ?? throw new InvalidOperationException("Unable to deserialize generator options.");
        var loadContext = AssemblyLoadContext.GetLoadContext(typeof(GenerationWorker).Assembly)
            ?? throw new InvalidOperationException("Unable to determine the target assembly load context.");

        Console.WriteLine("EF Docs Generator");
        Console.WriteLine("=================");
        Console.WriteLine();

        using var loader = new DbContextLoader(options.AssemblyPath!, loadContext);

        if (options.ListContexts)
        {
            var contextTypes = loader.FindDbContextTypes();
            Console.WriteLine($"Found {contextTypes.Count} DbContext type(s):");
            Console.WriteLine();
            foreach (var type in contextTypes)
            {
                Console.WriteLine($"  - {type.FullName}");
            }

            return 0;
        }

        Console.WriteLine($"Loading assembly: {options.AssemblyPath}");
        using var context = loader.CreateDbContext(options.ContextName);
        Console.WriteLine($"Using DbContext: {context.GetType().Name}");
        Console.WriteLine();

        var generator = new MermaidGenerator(options);

        Console.WriteLine($"Generating ER diagram: {options.OutputPath}");
        var outputDirectory = Path.GetDirectoryName(options.OutputPath);
        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        File.WriteAllText(options.OutputPath, generator.Generate(context));
        Console.WriteLine("  Done.");
        Console.WriteLine();

        if (options.GenerateEntityDocs)
        {
            Console.WriteLine($"Generating entity documentation in: {options.DocsPath}");
            generator.GenerateEntityDocs(context);
            Console.WriteLine("  Done.");
        }

        Console.WriteLine();
        Console.WriteLine("Generation complete!");
        return 0;
    }
}
