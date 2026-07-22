using System;
using System.Collections.Generic;
using System.Text;

namespace DbfPostgresMigrator.Models;

public class DbfField
{
    public int Index { get; set; }

    public string Name { get; set; } = "";

    public string DbfType { get; set; } = "";

    public int Length { get; set; }

    public int DecimalCount { get; set; }

    public string PostgreSqlType { get; set; } = "";

    public bool Import { get; set; } = true;
}