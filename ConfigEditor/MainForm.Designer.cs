namespace ConfigEditor;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private Label lblVersion;
    private TextBox txtVersion;
    private Label lblUptime;
    private TextBox txtUptime;
    private DataGridView dgvAccounts;
    private Button btnSave;
    private Button btnGeneratePasswords;

    private DataGridViewCheckBoxColumn colSelect;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colEnabled;
    private DataGridViewTextBoxColumn colUserName;
    private DataGridViewTextBoxColumn colPassword;
    private DataGridViewTextBoxColumn colPasswordType;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblVersion = new Label();
        txtVersion = new TextBox();
        lblUptime = new Label();
        txtUptime = new TextBox();
        dgvAccounts = new DataGridView();
        btnSave = new Button();
        btnGeneratePasswords = new Button();

        colSelect = new DataGridViewCheckBoxColumn();
        colId = new DataGridViewTextBoxColumn();
        colEnabled = new DataGridViewTextBoxColumn();
        colUserName = new DataGridViewTextBoxColumn();
        colPassword = new DataGridViewTextBoxColumn();
        colPasswordType = new DataGridViewTextBoxColumn();

        ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
        SuspendLayout();

        // lblVersion
        lblVersion.Text = "Version:";
        lblVersion.Font = new Font("Segoe UI", 10F);
        lblVersion.AutoSize = true;
        lblVersion.Location = new Point(20, 22);

        // txtVersion
        txtVersion.Font = new Font("Segoe UI", 10F);
        txtVersion.Location = new Point(100, 19);
        txtVersion.Size = new Size(280, 27);
        txtVersion.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        // lblUptime
        lblUptime.Text = "Uptime:";
        lblUptime.Font = new Font("Segoe UI", 10F);
        lblUptime.AutoSize = true;
        lblUptime.Location = new Point(420, 22);

        // txtUptime
        txtUptime.Font = new Font("Segoe UI", 10F);
        txtUptime.Location = new Point(500, 19);
        txtUptime.Size = new Size(260, 27);
        txtUptime.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // colSelect
        colSelect.HeaderText = "";
        colSelect.Name = "colSelect";
        colSelect.Width = 40;
        colSelect.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

        // colId
        colId.HeaderText = "ID";
        colId.Name = "colId";
        colId.FillWeight = 12;

        // colEnabled
        colEnabled.HeaderText = "Enabled";
        colEnabled.Name = "colEnabled";
        colEnabled.FillWeight = 10;

        // colUserName
        colUserName.HeaderText = "User Name";
        colUserName.Name = "colUserName";
        colUserName.FillWeight = 20;

        // colPassword
        colPassword.HeaderText = "Password";
        colPassword.Name = "colPassword";
        colPassword.FillWeight = 28;

        // colPasswordType
        colPasswordType.HeaderText = "Password Type";
        colPasswordType.Name = "colPasswordType";
        colPasswordType.FillWeight = 15;

        // dgvAccounts
        dgvAccounts.Location = new Point(20, 60);
        dgvAccounts.Size = new Size(740, 310);
        dgvAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAccounts.Columns.AddRange(colSelect, colId, colEnabled, colUserName, colPassword, colPasswordType);
        dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAccounts.AllowUserToAddRows = false;
        dgvAccounts.AllowUserToDeleteRows = false;
        dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAccounts.BackgroundColor = SystemColors.Window;
        dgvAccounts.RowHeadersVisible = false;
        dgvAccounts.Font = new Font("Segoe UI", 9.5F);
        dgvAccounts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvAccounts.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
        dgvAccounts.ColumnHeadersHeight = 35;
        dgvAccounts.RowTemplate.Height = 30;

        // btnSave
        btnSave.Text = "Save";
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Size = new Size(130, 40);
        btnSave.Location = new Point(20, 385);
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSave.BackColor = Color.FromArgb(0, 122, 204);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Click += BtnSave_Click;

        // btnGeneratePasswords
        btnGeneratePasswords.Text = "Generate Passwords";
        btnGeneratePasswords.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGeneratePasswords.Size = new Size(210, 40);
        btnGeneratePasswords.Location = new Point(170, 385);
        btnGeneratePasswords.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnGeneratePasswords.BackColor = Color.FromArgb(40, 167, 69);
        btnGeneratePasswords.ForeColor = Color.White;
        btnGeneratePasswords.FlatStyle = FlatStyle.Flat;
        btnGeneratePasswords.FlatAppearance.BorderSize = 0;
        btnGeneratePasswords.Cursor = Cursors.Hand;
        btnGeneratePasswords.Click += BtnGeneratePasswords_Click;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 441);
        Controls.Add(lblVersion);
        Controls.Add(txtVersion);
        Controls.Add(lblUptime);
        Controls.Add(txtUptime);
        Controls.Add(dgvAccounts);
        Controls.Add(btnSave);
        Controls.Add(btnGeneratePasswords);
        Text = "Config Editor";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(650, 400);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(245, 245, 245);

        ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
