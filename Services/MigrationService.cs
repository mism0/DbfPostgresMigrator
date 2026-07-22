using System.Globalization;
using System.Text;
using DbfPostgresMigrator.Models;
using DbfPostgresMigrator.Helpers;
using DotNetDBF;
using Npgsql;
using NpgsqlTypes;

namespace DbfPostgresMigrator.Services;

public class MigrationService
{
    public async Task<MigrationResult> MigrateAsync(
        string dbfFilePath,
        string connectionString,
        string tableName,
        List<DbfField> fields,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var result =
            new MigrationResult();

        if (!File.Exists(dbfFilePath))
        {
            throw new FileNotFoundException(
                "DBF file not found.",
                dbfFilePath);
        }

        var selectedFields =
            fields
                .Where(x => x.Import)
                .OrderBy(x => x.Index)
                .ToList();

        if (selectedFields.Count == 0)
        {
            throw new InvalidOperationException(
                "No fields selected.");
        }

        using var stream =
            File.OpenRead(dbfFilePath);

        var reader =
            new DBFReader(stream)
            {
                CharEncoding =
                    Encoding.GetEncoding(28591)
            };

        result.TotalRecords =
            reader.RecordCount;

        await using var connection =
            new NpgsqlConnection(
                connectionString);

        await connection.OpenAsync(
            cancellationToken);

        var columnNames =
            selectedFields
                .Select(x =>
                    $"\"{x.Name}\"");

        var copyCommand =
            $"""
            COPY "{tableName}"
            ({string.Join(",", columnNames)})
            FROM STDIN (FORMAT BINARY)
            """;

        await using var importer =
            await connection
                .BeginBinaryImportAsync(
                    copyCommand,
                    cancellationToken);

        int currentRecord = 0;

        object[]? row;

        while (
            (row =
                reader.NextRecord()) != null)
        {
            cancellationToken
                .ThrowIfCancellationRequested();

            currentRecord++;

            var validation =
                ValidateRow(
                    row,
                    selectedFields);

            if (!validation.IsValid)
            {
                result.SkippedRecords++;

                result.Errors.Add(
                    $"Row {currentRecord}: " +
                    validation.ErrorMessage);

                continue;
            }

            try
            {
                await importer.StartRowAsync(
                    cancellationToken);

                for (
    int i = 0;
    i < selectedFields.Count;
    i++)
                {
                    var field =
                        selectedFields[i];

                    var value =
                        validation.Values[i];

                    if (value == null)
                    {
                        await importer
                            .WriteNullAsync(
                                cancellationToken);
                    }
                    else
                    {
                        var npgsqlType =
                            NpgsqlDbTypeHelper
                                .GetDbType(
                                    field.PostgreSqlType);

                        await importer
                            .WriteAsync(
                                value,
                                npgsqlType,
                                cancellationToken);
                    }
                }

                result.ImportedRecords++;
            }
            catch (Exception ex)
            {
                result.ErrorRecords++;

                result.Errors.Add(
                    $"Row {currentRecord}: " +
                    ex.Message);
            }

            if (result.TotalRecords > 0)
            {
                var percentage =
                    (int)(
                        currentRecord *
                        100.0 /
                        result.TotalRecords);

                progress?.Report(
                    percentage);
            }
        }

        await importer.CompleteAsync(
            cancellationToken);

        progress?.Report(100);

        return result;
    }

    private RowValidationResult ValidateRow(
        object[] row,
        List<DbfField> fields)
    {
        var result =
            new RowValidationResult
            {
                IsValid = true
            };

        foreach (var field in fields)
        {
            try
            {
                var value =
                    row[field.Index];

                var converted =
                    ConvertValue(
                        value,
                        field);

                result.Values.Add(
                    converted);
            }
            catch (Exception ex)
            {
                result.IsValid = false;

                result.ErrorMessage =
                    $"Field '{field.Name}': " +
                    ex.Message;

                return result;
            }
        }

        return result;
    }

    private object? ConvertValue(
        object? value,
        DbfField field)
    {
        if (value == null ||
            value == DBNull.Value)
        {
            return null;
        }

        if (value is string text)
        {
            text =
                text.Trim();

            if (string.IsNullOrWhiteSpace(
                text))
            {
                return null;
            }

            if (field.PostgreSqlType
                .StartsWith(
                    "BOOLEAN",
                    StringComparison.OrdinalIgnoreCase))
            {
                return ConvertBoolean(
                    text);
            }

            if (field.PostgreSqlType
                .StartsWith(
                    "NUMERIC",
                    StringComparison.OrdinalIgnoreCase))
            {
                return decimal.Parse(
                    text,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture);
            }

            return text;
        }

        if (value is DateTime dateTime)
        {
            if (dateTime ==
                DateTime.MinValue)
            {
                return null;
            }

            return dateTime.Date;
        }

        if (value is decimal decimalValue)
        {
            return decimalValue;
        }

        if (value is bool boolValue)
        {
            return boolValue;
        }

        return value;
    }

    private bool ConvertBoolean(
        string value)
    {
        return value
            .Trim()
            .ToUpperInvariant() switch
        {
            "T" => true,
            "TRUE" => true,
            "Y" => true,
            "YES" => true,
            "1" => true,

            "F" => false,
            "FALSE" => false,
            "N" => false,
            "NO" => false,
            "0" => false,

            _ => throw new FormatException(
                $"Invalid logical value '{value}'.")
        };
    }
}