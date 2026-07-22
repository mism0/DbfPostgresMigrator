using DbfPostgresMigrator.Models;
using Npgsql;

namespace DbfPostgresMigrator.Services;

public class PostgreSqlService
{
    public async Task<bool> TestConnectionAsync(
        string connectionString)
    {
        await using var connection =
            new NpgsqlConnection(
                connectionString);

        await connection.OpenAsync();

        return connection.State ==
               System.Data.ConnectionState.Open;
    }

    public async Task<bool> TableExistsAsync(
        string connectionString,
        string tableName)
    {
        await using var connection =
            new NpgsqlConnection(
                connectionString);

        await connection.OpenAsync();

        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM information_schema.tables
                WHERE table_schema = 'public'
                AND table_name = @tableName
            );
            """;

        await using var command =
            new NpgsqlCommand(
                sql,
                connection);

        command.Parameters.AddWithValue(
            "tableName",
            tableName);

        var result =
            await command.ExecuteScalarAsync();

        return result is true;
    }

    public async Task PrepareTableAsync(
        string connectionString,
        string tableName,
        List<DbfField> fields,
        MigrationMode mode)
    {
        var exists =
            await TableExistsAsync(
                connectionString,
                tableName);

        if (mode ==
            MigrationMode.CreateNew)
        {
            if (exists)
            {
                throw new InvalidOperationException(
                    $"Table '{tableName}' already exists.");
            }

            await CreateTableAsync(
                connectionString,
                tableName,
                fields);

            return;
        }
        /*
        if (mode ==
            MigrationMode.DropAndRecreate)
        {
            if (exists)
            {
                await DropTableAsync(
                    connectionString,
                    tableName);
            }

            await CreateTableAsync(
                connectionString,
                tableName,
                fields);

            return;
        }
        */

        if (mode ==
            MigrationMode.Append)
        {
            if (!exists)
            {
                throw new InvalidOperationException(
                    $"Table '{tableName}' does not exist.");
            }
        }
    }

    public async Task CreateTableAsync(
        string connectionString,
        string tableName,
        List<DbfField> fields)
    {
        await using var connection =
            new NpgsqlConnection(
                connectionString);

        await connection.OpenAsync();

        var columns =
            fields
                .Where(x => x.Import)
                .Select(x =>
                    $"\"{x.Name}\" {x.PostgreSqlType}");

        var sql =
            $"""
            CREATE TABLE "{tableName}"
            (
                {string.Join(",\n", columns)}
            );
            """;

        await using var command =
            new NpgsqlCommand(
                sql,
                connection);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DropTableAsync(
        string connectionString,
        string tableName)
    {
        await using var connection =
            new NpgsqlConnection(
                connectionString);

        await connection.OpenAsync();

        var sql =
            $"""
            DROP TABLE IF EXISTS
            "{tableName}";
            """;

        await using var command =
            new NpgsqlCommand(
                sql,
                connection);

        await command.ExecuteNonQueryAsync();
    }
}