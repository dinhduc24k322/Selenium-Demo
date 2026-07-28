using System.IO;
using Serilog;

class Program
{
    static void Main(string[] args)
    {
        File.WriteAllText(
            Path.Combine(AppContext.BaseDirectory, "program.txt"),
            "Program Started");

        Logger.Initialize();

        Logger.Info("Application Started");

        SignIn.Run();

        Log.CloseAndFlush();
    }
}