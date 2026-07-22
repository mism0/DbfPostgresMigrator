using Npgsql;

namespace DbfPostgresMigrator.Configuration;

public static class AppConfiguration
{
    public static string PostgreSqlConnectionString
    {
        get
        {
            var builder =
                new NpgsqlConnectionStringBuilder
                {
                    Host =
                        GetRequired("POSTGRES_HOST"),

                    Port =
                        int.Parse(
                            GetRequired(
                                "POSTGRES_PORT")),

                    Database =
                        GetRequired(
                            "POSTGRES_DATABASE"),

                    Username =
                        GetRequired(
                            "POSTGRES_USERNAME"),

                    Password =
                        GetRequired(
                            "POSTGRES_PASSWORD")
                };

            return builder.ConnectionString;
        }
    }

    private static string GetRequired(
        string name)
    {
        var value =
            Environment.GetEnvironmentVariable(
                name);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Environment variable '{name}' " +
                "is missing.");
        }

        return value;
    }
}