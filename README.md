# DbfPostgresMigrator

**DbfPostgresMigrator** is a Windows desktop application built with **C# and .NET 10** that makes it easy to migrate legacy **DBF (dBase) database files** into **PostgreSQL**.

The application reads DBF file structures and records using **DotNetDBF**, automatically detects field data types, maps them to appropriate PostgreSQL data types, creates the target PostgreSQL table, validates records, and efficiently imports the data using PostgreSQL's bulk `COPY` functionality through **Npgsql**.

## Features

* Browse and select `.DBF` files
* Automatically detect DBF field structures
* Detect field types such as:

  * String
  * DateTime
  * Decimal
  * Boolean
  * Integer
  * Long
  * Double
  * Float
* Automatically map DBF/.NET types to PostgreSQL types
* Select which DBF fields to migrate
* Automatically generate PostgreSQL table structures
* Validate DBF records before importing
* Handle empty and `NULL` values
* Convert DBF logical values to PostgreSQL Boolean values
* Convert DBF dates to PostgreSQL `DATE`
* Convert numeric values to PostgreSQL `NUMERIC`
* Bulk import records using PostgreSQL binary `COPY`
* Display migration progress
* Track imported, skipped, and failed records
* Record detailed migration errors
* Support multiple migration modes:

  * **Create New** – Create a new PostgreSQL table and import data
  * **Drop and Recreate** – Delete an existing table, recreate it, and import fresh data
  * **Append** – Add DBF records to an existing PostgreSQL table
* PostgreSQL connection configuration using environment variables with `DotNetEnv`
* Keep database credentials outside the source code using `.env`

## Technology Stack

* **C#**
* **.NET 10**
* **Windows Forms**
* **DotNetDBF** – DBF file reading
* **Npgsql** – PostgreSQL connectivity and bulk data import
* **DotNetEnv** – Environment variable and `.env` configuration
* **PostgreSQL**

## Migration Workflow

```text
DBF File
   │
   ▼
Select DBF File
   │
   ▼
Read DBF Structure
   │
   ▼
Detect Field Types
   │
   ▼
Map DBF Types to PostgreSQL Types
   │
   ▼
Select Fields to Import
   │
   ▼
Choose Migration Mode
   │
   ├── Create New
   ├── Drop and Recreate
   └── Append
   │
   ▼
Prepare PostgreSQL Table
   │
   ▼
Validate DBF Records
   │
   ├── Valid Records ──────► PostgreSQL COPY
   │
   └── Invalid Records ────► Error Log
   │
   ▼
Migration Complete
```

## Example Type Mapping

| DBF / .NET Type   | PostgreSQL Type    |
| ----------------- | ------------------ |
| `System.String`   | `VARCHAR(n)`       |
| `System.DateTime` | `DATE`             |
| `System.Decimal`  | `NUMERIC(n,d)`     |
| `System.Boolean`  | `BOOLEAN`          |
| `System.Int32`    | `INTEGER`          |
| `System.Int64`    | `BIGINT`           |
| `System.Double`   | `DOUBLE PRECISION` |
| `System.Single`   | `REAL`             |

## Migration Modes

### Create New

Creates a new PostgreSQL table. If the table already exists, the migration will stop with an error.

Recommended for a first-time migration.

### Drop and Recreate

Drops the existing PostgreSQL table and creates it again using the DBF structure before importing the data.

Recommended when you want to completely replace the PostgreSQL data with a fresh copy from the DBF.

> **Warning:** This mode deletes the existing PostgreSQL table and its data.

### Append

Keeps the existing PostgreSQL table and adds the DBF records to it.

Recommended when adding new data to an existing table.

> **Note:** Append does not automatically detect duplicate records. If duplicate prevention is required, a future **Upsert** migration mode can be implemented using a primary key or unique key.

## Environment Configuration

Database credentials are stored in a `.env` file instead of being hard-coded in the application.

Example:

```env
POSTGRES_HOST=localhost
POSTGRES_PORT=5432
POSTGRES_DATABASE=mydatabase
POSTGRES_USERNAME=postgres
POSTGRES_PASSWORD=your_password
```

The `.env` file should not be committed to source control.

Add the following to `.gitignore`:

```gitignore
.env
```

## Project Structure

```text
DbfPostgresMigrator
│
├── Configuration
│   └── AppConfiguration.cs
│
├── Helpers
│   ├── TypeMappingHelper.cs
│   └── NpgsqlDbTypeHelper.cs
│
├── Models
│   ├── DbfField.cs
│   ├── MigrationMode.cs
│   ├── MigrationResult.cs
│   └── RowValidationResult.cs
│
├── Services
│   ├── DbfReaderService.cs
│   ├── PostgreSqlService.cs
│   └── MigrationService.cs
│
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
├── .env
└── DbfPostgresMigrator.csproj
```

## Purpose

DbfPostgresMigrator is designed to simplify the migration of legacy DBF-based applications and databases into modern PostgreSQL environments. It provides a user-friendly interface for developers and system administrators who need to move legacy data into PostgreSQL without manually writing database conversion scripts.

The project can also serve as a foundation for future features such as:

* Upsert-based migration
* Primary key detection
* Duplicate record detection
* DBF-to-PostgreSQL synchronization
* Scheduled migrations
* Multiple DBF file migration
* Migration history and audit logs
* Data transformation rules
* CSV and other legacy database formats
* Migration preview and data validation
* Resume interrupted migrations
* Detailed migration reports
