namespace DbfPostgresMigrator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtDbfFile = new TextBox();
            btnBrowse = new Button();
            dgvFields = new DataGridView();
            label2 = new Label();
            txtConnectionString = new TextBox();
            label3 = new Label();
            txtTableName = new TextBox();
            btnTestConnection = new Button();
            btnConvert = new Button();
            progressBar1 = new ProgressBar();
            label4 = new Label();
            txtLog = new TextBox();
            label5 = new Label();
            cmbMigrationMode = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvFields).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 82);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "DBF File:";
            // 
            // txtDbfFile
            // 
            txtDbfFile.Location = new Point(57, 100);
            txtDbfFile.Name = "txtDbfFile";
            txtDbfFile.Size = new Size(596, 23);
            txtDbfFile.TabIndex = 1;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(672, 99);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(75, 23);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // dgvFields
            // 
            dgvFields.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFields.Location = new Point(57, 146);
            dgvFields.Name = "dgvFields";
            dgvFields.Size = new Size(690, 150);
            dgvFields.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 308);
            label2.Name = "label2";
            label2.Size = new Size(106, 15);
            label2.TabIndex = 4;
            label2.Text = "Connection String:";
            // 
            // txtConnectionString
            // 
            txtConnectionString.Location = new Point(74, 326);
            txtConnectionString.Name = "txtConnectionString";
            txtConnectionString.Size = new Size(596, 23);
            txtConnectionString.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 370);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 6;
            label3.Text = "Table Name:";
            // 
            // txtTableName
            // 
            txtTableName.Location = new Point(152, 367);
            txtTableName.Name = "txtTableName";
            txtTableName.Size = new Size(167, 23);
            txtTableName.TabIndex = 7;
            // 
            // btnTestConnection
            // 
            btnTestConnection.Location = new Point(90, 426);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(174, 23);
            btnTestConnection.TabIndex = 8;
            btnTestConnection.Text = "Test Connection";
            btnTestConnection.UseVisualStyleBackColor = true;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(562, 426);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(75, 23);
            btnConvert.TabIndex = 9;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(90, 466);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(673, 23);
            progressBar1.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 505);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 11;
            label4.Text = "Log:";
            // 
            // txtLog
            // 
            txtLog.Location = new Point(90, 523);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(229, 23);
            txtLog.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 9);
            label5.Name = "label5";
            label5.Size = new Size(96, 15);
            label5.TabIndex = 13;
            label5.Text = "Migration Mode:";
            // 
            // cmbMigrationMode
            // 
            cmbMigrationMode.FormattingEnabled = true;
            cmbMigrationMode.Location = new Point(62, 39);
            cmbMigrationMode.Name = "cmbMigrationMode";
            cmbMigrationMode.Size = new Size(121, 23);
            cmbMigrationMode.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 683);
            Controls.Add(cmbMigrationMode);
            Controls.Add(label5);
            Controls.Add(txtLog);
            Controls.Add(label4);
            Controls.Add(progressBar1);
            Controls.Add(btnConvert);
            Controls.Add(btnTestConnection);
            Controls.Add(txtTableName);
            Controls.Add(label3);
            Controls.Add(txtConnectionString);
            Controls.Add(label2);
            Controls.Add(dgvFields);
            Controls.Add(btnBrowse);
            Controls.Add(txtDbfFile);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFields).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtDbfFile;
        private Button btnBrowse;
        private DataGridView dgvFields;
        private Label label2;
        private TextBox txtConnectionString;
        private Label label3;
        private TextBox txtTableName;
        private Button btnTestConnection;
        private Button btnConvert;
        private ProgressBar progressBar1;
        private Label label4;
        private TextBox txtLog;
        private Label label5;
        private ComboBox cmbMigrationMode;
    }
}
