using System.Diagnostics;
using ConfigEditor.Models;

namespace ConfigEditor;

public partial class MainForm : Form
{
    private Config _config = null!;
    private readonly string _configPath;
    private readonly string _scriptPath;
    private readonly string _passwordsFilePath;

    public MainForm()
    {
        InitializeComponent();

        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        _configPath = Path.Combine(baseDir, "config.xml");
        _scriptPath = Path.Combine(baseDir, "generate_passwords.sh");
        _passwordsFilePath = Path.Combine(baseDir, "new_passwords.txt");

        dgvAccounts.CurrentCellDirtyStateChanged += (s, e) =>
        {
            if (dgvAccounts.CurrentCell is DataGridViewCheckBoxCell)
                dgvAccounts.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };

        LoadConfig();
    }

    private void LoadConfig()
    {
        try
        {
            _config = Config.LoadFromFile(_configPath);
            DisplayConfig();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading config.xml:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DisplayConfig()
    {
        txtVersion.Text = _config.Version;
        txtUptime.Text = _config.Uptime.ToString();

        dgvAccounts.Rows.Clear();
        foreach (var acc in _config.Accounts)
        {
            dgvAccounts.Rows.Add(
                false,
                acc.Id.ToString(),
                acc.Enabled.ToString(),
                acc.UserName,
                acc.Password,
                acc.PasswordType
            );
        }
    }

    private void UpdateConfigFromUI()
    {
        _config.Version = txtVersion.Text;

        if (long.TryParse(txtUptime.Text, out long uptime))
            _config.Uptime = uptime;

        _config.Accounts.Clear();
        foreach (DataGridViewRow row in dgvAccounts.Rows)
        {
            _config.Accounts.Add(new Account
            {
                Id = int.Parse(row.Cells["colId"].Value?.ToString() ?? "0"),
                Enabled = int.Parse(row.Cells["colEnabled"].Value?.ToString() ?? "0"),
                UserName = row.Cells["colUserName"].Value?.ToString() ?? "",
                Password = row.Cells["colPassword"].Value?.ToString() ?? "",
                PasswordType = row.Cells["colPasswordType"].Value?.ToString() ?? "plaintext"
            });
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            UpdateConfigFromUI();
            _config.SaveToFile(_configPath);
            MessageBox.Show("config.xml saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving config.xml:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnGeneratePasswords_Click(object? sender, EventArgs e)
    {
        var selectedUsers = new List<string>();

        foreach (DataGridViewRow row in dgvAccounts.Rows)
        {
            if (row.Cells["colSelect"].Value is true)
            {
                var userName = row.Cells["colUserName"].Value?.ToString();
                if (!string.IsNullOrEmpty(userName))
                    selectedUsers.Add(userName);
            }
        }

        if (selectedUsers.Count == 0)
        {
            MessageBox.Show("Please select at least one user to generate a password for.",
                "No users selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var args = string.Join(" ", selectedUsers.Select(u => $"\"{u}\""));
            var scriptUnix = _scriptPath.Replace("\\", "/");

            var psi = new ProcessStartInfo
            {
                FileName = "bash",
                Arguments = $"\"{scriptUnix}\" {args}",
                WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null)
            {
                MessageBox.Show("Failed to start bash. Make sure Git for Windows or WSL is installed.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                var error = process.StandardError.ReadToEnd();
                MessageBox.Show($"Script error:\n{error}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(_passwordsFilePath))
            {
                MessageBox.Show("Password file was not generated by the script.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var newPasswords = new Dictionary<string, string>();
            foreach (var line in File.ReadAllLines(_passwordsFilePath))
            {
                var parts = line.Split(':', 2);
                if (parts.Length == 2)
                    newPasswords[parts[0]] = parts[1];
            }

            foreach (DataGridViewRow row in dgvAccounts.Rows)
            {
                var userName = row.Cells["colUserName"].Value?.ToString() ?? "";
                if (newPasswords.TryGetValue(userName, out var newPass))
                {
                    row.Cells["colPassword"].Value = newPass;
                    row.Cells["colPasswordType"].Value = "plaintext";
                    row.Cells["colSelect"].Value = false;
                }
            }

            File.Delete(_passwordsFilePath);

            MessageBox.Show(
                $"Passwords generated for {newPasswords.Count} user(s).\n" +
                "Don't forget to click Save to write changes to config.xml.",
                "Passwords Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(
                "Could not find 'bash'. Please install one of:\n" +
                "- Git for Windows (https://git-scm.com)\n" +
                "- Windows Subsystem for Linux (WSL)",
                "Bash not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating passwords:\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
