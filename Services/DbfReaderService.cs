using System.Text;
using DbfPostgresMigrator.Helpers;
using DbfPostgresMigrator.Models;
using DotNetDBF;

namespace DbfPostgresMigrator.Services;

public class DbfReaderService
{
    public List<DbfField> GetFields(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "DBF file was not found.",
                filePath);
        }

        using var stream =
            File.OpenRead(filePath);

        var reader = new DBFReader(stream)
        {
            CharEncoding = Encoding.GetEncoding(28591)
        };

        var fields = new List<DbfField>();

        for (int i = 0;
             i < reader.Fields.Length;
             i++)
        {
            var field =
                reader.Fields[i];


            Type fieldType =
                field.Type;

            var length =
                field.FieldLength;

            var decimalCount =
                field.DecimalCount;

            System.Diagnostics.Debug.WriteLine(
    $"Field Name: {field.Name}");

            System.Diagnostics.Debug.WriteLine(
                $"Type Value: {field.Type}");

            System.Diagnostics.Debug.WriteLine(
                $"Type Class: {field.Type?.GetType().FullName}");

            System.Diagnostics.Debug.WriteLine(
                $"Length: {field.FieldLength}");

            System.Diagnostics.Debug.WriteLine(
                $"Decimals: {field.DecimalCount}");

            System.Diagnostics.Debug.WriteLine(
                "--------------------------------");

            var postgresType =
                TypeMappingHelper
                    .MapToPostgreSql(
                        fieldType,
                        length,
                        decimalCount);

            fields.Add(
                new DbfField
                {
                    Index = i,

                    Name =
                        field.Name.Trim(),

                    DbfType =
                        fieldType.Name,

                    Length =
                        length,

                    DecimalCount =
                        decimalCount,

                    PostgreSqlType =
                        postgresType,

                    Import = true
                });
        }

        return fields;
    }
}