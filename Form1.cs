using DbfPostgresMigrator.Models;
using DbfPostgresMigrator.Services;
using DbfPostgresMigrator.Configuration;

namespace DbfPostgresMigrator;

public partial class Form1 : Form
{
    private readonly DbfReaderService _dbfReaderService = new();
    private readonly PostgreSqlService _postgresSqlService = new();
    private readonly MigrationService _migrationService = new();


    private List<DbfField> _fields = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(
        object sender,
        EventArgs e)
    {
        cmbMigrationMode.DataSource =
            Enum.GetValues<MigrationMode>();
    }

    private void btnBrowse_Click(
           object sender,
           EventArgs e)
    {
        using var dialog =
            new OpenFileDialog
            {
                Filter =
                    "DBF Files (*.dbf)|*.dbf|" +
                    "All Files (*.*)|*.*"
            };

        if (dialog.ShowDialog() !=
            DialogResult.OK)
        {
            return;
        }

        txtDbfFile.Text =
            dialog.FileName;

        try
        {
            _fields =
                _dbfReaderService
                    .GetFields(
                        dialog.FileName);

            dgvFields.DataSource = null;

            dgvFields.AutoGenerateColumns = false;

            dgvFields.Columns.Clear();

            dgvFields.Columns.Add(
                new DataGridViewCheckBoxColumn
                {
                    DataPropertyName = "Import",
                    HeaderText = "Import",
                    Width = 60
                });

            dgvFields.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Index",
                    HeaderText = "Index",
                    ReadOnly = true,
                    Width = 60
                });

            dgvFields.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Name",
                    HeaderText = "DBF Field",
                    ReadOnly = true,
                    Width = 120
                });

            dgvFields.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "DbfType",
                    HeaderText = "DBF Type",
                    ReadOnly = true,
                    Width = 80
                });

            dgvFields.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Length",
                    HeaderText = "Length",
                    ReadOnly = true,
                    Width = 80
                });

            dgvFields.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "DecimalCount",
                    HeaderText = "Decimals",
                    ReadOnly = true,
                    Width = 80
                });

            dgvFields.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PostgreSqlType",
                    HeaderText = "PostgreSQL Type",
                    Width = 150
                });

            dgvFields.DataSource = _fields;

            txtLog.AppendText(
                $"Loaded DBF: {dialog.FileName}\r\n");

            txtLog.AppendText(
                $"Fields found: {_fields.Count}\r\n");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }


    //Host=localhost;Port=5432;Database=testenv;Username=postgres;Password=fujiko12
    /*
        private async void btnTestConnection_Click(
        object sender,
        EventArgs e)
        {
            try
            {
                txtLog.AppendText(
                    "Testing PostgreSQL connection...\r\n");

                var success =
                    await _postgresSqlService
                        .TestConnectionAsync(
                            txtConnectionString.Text);

                if (success)
                {
                    txtLog.AppendText(
                        "PostgreSQL connection successful!\r\n");

                    MessageBox.Show(
                        "Connection successful!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                txtLog.AppendText(
                    $"Connection failed: {ex.Message}\r\n");

                MessageBox.Show(
                    ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        */

    private async void btnTestConnection_Click(
    object sender,
    EventArgs e)
    {
        try
        {
            txtLog.AppendText(
                "Testing PostgreSQL connection...\r\n");

            var success =
                await _postgresSqlService
                    .TestConnectionAsync(
                        AppConfiguration
                            .PostgreSqlConnectionString);

            if (success)
            {
                txtLog.AppendText(
                    "PostgreSQL connection successful!\r\n");

                MessageBox.Show(
                    "PostgreSQL connection successful!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            txtLog.AppendText(
                $"Connection failed: {ex.Message}\r\n");

            MessageBox.Show(
                ex.Message,
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void btnConvert_Click(
     object sender,
     EventArgs e)
    {
        try
        {
            if (_fields.Count == 0)
            {
                MessageBox.Show(
                    "Please select a DBF file.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtTableName.Text))
            {
                MessageBox.Show(
                    "Please enter table name.");

                return;
            }

            if (cmbMigrationMode.SelectedItem
                is not MigrationMode migrationMode)
            {
                MessageBox.Show(
                    "Please select migration mode.");

                return;
            }

            btnConvert.Enabled = false;

            progressBar1.Value = 0;

            txtLog.Clear();

            txtLog.Multiline = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Height = 100;

            txtLog.AppendText(
                "Preparing PostgreSQL table...\r\n");

            var connectionString =
                AppConfiguration
                    .PostgreSqlConnectionString;

            await _postgresSqlService
                .PrepareTableAsync(
                    connectionString,
                    txtTableName.Text.Trim(),
                    _fields,
                    migrationMode);

            txtLog.AppendText(
                "Table preparation complete.\r\n");

            txtLog.AppendText(
                "Starting migration...\r\n");

            var progress =
                new Progress<int>(
                    value =>
                    {
                        progressBar1.Value =
                            Math.Min(
                                value,
                                100);
                    });

            var result =
                await _migrationService
                    .MigrateAsync(
                        txtDbfFile.Text,
                        connectionString,
                        txtTableName.Text.Trim(),
                        _fields,
                        progress);

            progressBar1.Value = 100;

            txtLog.AppendText(
                "\r\nMigration completed!\r\n");

            txtLog.AppendText(
                $"Total: {result.TotalRecords:N0}\r\n");

            txtLog.AppendText(
                $"Imported: {result.ImportedRecords:N0}\r\n");

            txtLog.AppendText(
                $"Skipped: {result.SkippedRecords:N0}\r\n");

            txtLog.AppendText(
                $"Errors: {result.ErrorRecords:N0}\r\n");

            if (result.Errors.Count > 0)
            {
                txtLog.AppendText(
                    "\r\nError Details:\r\n");

                foreach (
                    var error
                    in result.Errors)
                {
                    txtLog.AppendText(
                        error + "\r\n");
                }
            }

            MessageBox.Show(
                $"Migration completed!\n\n" +
                $"Total: {result.TotalRecords:N0}\n" +
                $"Imported: {result.ImportedRecords:N0}\n" +
                $"Skipped: {result.SkippedRecords:N0}\n" +
                $"Errors: {result.ErrorRecords:N0}",
                "Migration Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            txtLog.AppendText(
                $"Migration failed:\r\n" +
                $"{ex.Message}\r\n");

            MessageBox.Show(
                ex.ToString(),
                "Migration Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnConvert.Enabled = true;
        }
    }

    private void AddLog(string message)
    {
        var lines = txtLog
            .Lines
            .ToList();

        lines.Add(message);

        // Keep only the latest 5 lines
        if (lines.Count > 5)
        {
            lines = lines
                .Skip(lines.Count - 5)
                .ToList();
        }

        txtLog.Lines = lines.ToArray();

        // Automatically scroll to bottom
        txtLog.SelectionStart =
            txtLog.Text.Length;

        txtLog.ScrollToCaret();
    }
}



/*
namespace DbfPostgresMigrator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
    }
}
 */