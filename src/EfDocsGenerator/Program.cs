using System.Reflection;
using EfDocsGenerator;

var options = CliOptions.Parse(args);

if (!options.Validate(out var error))
{
    Console.Error.WriteLine(error);
    Console.Error.WriteLine("Use --help for usage information.");
    return 1;
}

try
{
    return TargetAssemblyRunner.Run(options);
}
catch (Exception ex)
{
    var exceptionToReport = ex;
    if (ex is TargetInvocationException { InnerException: not null } invocationException)
    {
        exceptionToReport = invocationException.InnerException!;
    }

    Console.Error.WriteLine($"Error: {exceptionToReport.Message}");
#if DEBUG
    Console.Error.WriteLine(exceptionToReport.StackTrace);
#endif
    return 1;
}
