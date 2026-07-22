namespace DbfPostgresMigrator.Helpers;

public static class TypeMappingHelper
{
    public static string MapToPostgreSql(
        Type fieldType,
        int length,
        int decimalCount)
    {
        if (fieldType == typeof(string))
        {
            return $"VARCHAR({length})";
        }

        if (fieldType == typeof(DateTime))
        {
            return "DATE";
        }

        if (fieldType == typeof(decimal))
        {
            if (decimalCount > 0)
            {
                return $"NUMERIC({length},{decimalCount})";
            }

            return $"NUMERIC({length})";
        }

        if (fieldType == typeof(bool))
        {
            return "BOOLEAN";
        }

        if (fieldType == typeof(int))
        {
            return "INTEGER";
        }

        if (fieldType == typeof(long))
        {
            return "BIGINT";
        }

        if (fieldType == typeof(double))
        {
            return "DOUBLE PRECISION";
        }

        if (fieldType == typeof(float))
        {
            return "REAL";
        }

        return "TEXT";
    }
}