namespace DbfPostgresMigrator.Models;

public class MigrationResult
{
    public int TotalRecords { get; set; }

    public int ImportedRecords { get; set; }

    public int SkippedRecords { get; set; }

    public int ErrorRecords { get; set; }

    public List<string> Errors { get; set; } = new();
}