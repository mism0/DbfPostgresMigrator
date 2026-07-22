namespace DbfPostgresMigrator.Models;

public class RowValidationResult
{
    public bool IsValid { get; set; }

    public List<object?> Values { get; set; } = new();

    public string ErrorMessage { get; set; } = "";
}