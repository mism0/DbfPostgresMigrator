using NpgsqlTypes;

namespace DbfPostgresMigrator.Helpers;

public static class NpgsqlDbTypeHelper
{
    public static NpgsqlDbType GetDbType(
        string postgresType)
    {
        var type =
            postgresType
                .Trim()
                .ToUpperInvariant();

        if (type.StartsWith("VARCHAR"))
        {
            return NpgsqlDbType.Varchar;
        }

        if (type.StartsWith("CHARACTER VARYING"))
        {
            return NpgsqlDbType.Varchar;
        }

        if (type.StartsWith("CHAR"))
        {
            return NpgsqlDbType.Char;
        }

        if (type == "TEXT")
        {
            return NpgsqlDbType.Text;
        }

        if (type == "DATE")
        {
            return NpgsqlDbType.Date;
        }

        if (type.StartsWith("NUMERIC"))
        {
            return NpgsqlDbType.Numeric;
        }

        if (type == "BOOLEAN")
        {
            return NpgsqlDbType.Boolean;
        }

        if (type == "INTEGER")
        {
            return NpgsqlDbType.Integer;
        }

        if (type == "BIGINT")
        {
            return NpgsqlDbType.Bigint;
        }

        if (type == "DOUBLE PRECISION")
        {
            return NpgsqlDbType.Double;
        }

        if (type == "REAL")
        {
            return NpgsqlDbType.Real;
        }

        return NpgsqlDbType.Text;
    }
}