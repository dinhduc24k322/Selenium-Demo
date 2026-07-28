using Serilog;
using System.IO;
public static class Logger
{
    private static bool _initialized = false;

    public static void Initialize()
    {
        if (_initialized)
            return;

        const string template = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}";

        var logPath = Path.Combine(AppContext.BaseDirectory, "Logs", "log-.txt");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console(outputTemplate: template)
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                outputTemplate: template,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .CreateLogger();

        Log.Information("Logger Initialized");

        _initialized = true;
    }

    public static void Info(string message)
    {
        Log.Information(message);
    }

    public static void Warning(string message)
    {
        Log.Warning(message);
    }

    public static void Error(string message)
    {
        Log.Error(message);
    }
}