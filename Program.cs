using DotNetEnv;

namespace DbfPostgresMigrator;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var envPath =
            Path.Combine(
                AppContext.BaseDirectory,
                ".env");

        Env.Load(envPath);

        ApplicationConfiguration.Initialize();

        Application.Run(
            new Form1());
    }
}