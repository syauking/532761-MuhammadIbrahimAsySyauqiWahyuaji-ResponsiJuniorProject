using System.Data;
using Npgsql;
using PayrollApp.Data;
using PayrollApp.Models;

namespace PayrollApp;

public class MainForm : Form
{
    private readonly TextBox txtName = new();
    private readonly ComboBox cmbProject = new();
    private readonly ComboBox cmbStatus = new();
    private readonly NumericUpDown numFeatures = new();
    private readonly NumericUpDown numBugs = new();
    private readonly DataGridView grid = new();
    private int? selectedId = null;

    public MainForm()
    {
        Text = "Developer Team Performance Tracker";
        ClientSize = new Size(900, 780);
        MinimumSize = new Size(780, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);

        BuildHeader();
        BuildDeveloperData();
        BuildPerformanceData();
        BuildButtons();
        BuildGrid();

        Load += (_, _) => { LoadProjects(); LoadGrid(); };
    }

    // ---------- UI ----------

    private static Label MakeLabel(string text, int x, int y, bool bold = false)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular)
        };
    }

    private void BuildHeader()
    {
        var header = new Panel { Location = new Point(0, 0), Size = new Size(900, 105), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

        var logo = new Panel { Location = new Point(20, 12), Size = new Size(100, 80), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.Gainsboro };
        logo.Controls.Add(new Label { Text = "LOGO", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 11F, FontStyle.Bold) });

        var title = new Label
        {
            Text = "App Title",
            Location = new Point(0, 14),
            Size = new Size(900, 42),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var subtitle = new Label
        {
            Text = "Developer Team Performance Tracker",
            Location = new Point(0, 58),
            Size = new Size(900, 26),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.DimGray,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        // The logo is added first so it stays on top of the full-width title labels.
        header.Controls.Add(logo);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        Controls.Add(header);

        Controls.Add(new Panel { Location = new Point(20, 106), Size = new Size(860, 1), BackColor = Color.Gray, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right });
    }

    private void BuildDeveloperData()
    {
        var gb = new GroupBox { Text = "DEVELOPER DATA", Location = new Point(20, 120), Size = new Size(860, 160), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

        gb.Controls.Add(MakeLabel("Developer name", 15, 28));
        txtName.Location = new Point(15, 50);
        txtName.Size = new Size(830, 27);
        txtName.PlaceholderText = "Enter developer name";
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gb.Controls.Add(txtName);

        gb.Controls.Add(MakeLabel("Select project", 15, 92));
        cmbProject.Location = new Point(15, 114);
        cmbProject.Size = new Size(405, 27);
        cmbProject.DropDownStyle = ComboBoxStyle.DropDownList;
        gb.Controls.Add(cmbProject);

        gb.Controls.Add(MakeLabel("Contract status", 440, 92));
        cmbStatus.Location = new Point(440, 114);
        cmbStatus.Size = new Size(405, 27);
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Items.AddRange(new object[] { "Permanent", "Contract", "Freelance", "Probation" });
        gb.Controls.Add(cmbStatus);

        Controls.Add(gb);
    }

    private void BuildPerformanceData()
    {
        var gb = new GroupBox { Text = "PERFORMANCE DATA", Location = new Point(20, 290), Size = new Size(860, 105), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

        gb.Controls.Add(MakeLabel("Features Done :", 15, 31, true));
        numFeatures.Location = new Point(150, 27);
        numFeatures.Size = new Size(100, 27);
        numFeatures.Maximum = 100000;
        gb.Controls.Add(numFeatures);
        gb.Controls.Add(MakeLabel("(Number of features completed)", 265, 31));

        gb.Controls.Add(MakeLabel("Bug count :", 15, 68, true));
        numBugs.Location = new Point(150, 64);
        numBugs.Size = new Size(100, 27);
        numBugs.Maximum = 100000;
        gb.Controls.Add(numBugs);
        gb.Controls.Add(MakeLabel("(Number of bugs found)", 265, 68));

        Controls.Add(gb);
    }

    private void BuildButtons()
    {
        var btnInsert = new Button { Text = "INSERT", Location = new Point(20, 410), Size = new Size(130, 38) };
        var btnUpdate = new Button { Text = "UPDATE", Location = new Point(165, 410), Size = new Size(130, 38) };
        var btnDelete = new Button { Text = "DELETE", Location = new Point(310, 410), Size = new Size(130, 38) };
        btnInsert.Click += (_, _) => InsertDeveloper();
        btnUpdate.Click += (_, _) => UpdateDeveloper();
        btnDelete.Click += (_, _) => DeleteDeveloper();
        Controls.AddRange(new Control[] { btnInsert, btnUpdate, btnDelete });
    }

    private void BuildGrid()
    {
        Controls.Add(MakeLabel("TEAM PERFORMANCE LIST", 20, 462, true));

        grid.Location = new Point(20, 488);
        grid.Size = new Size(860, 272);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.WhiteSmoke;
        grid.SelectionChanged += (_, _) => FillFormFromGrid();
        Controls.Add(grid);
    }

    // ---------- Data loading ----------

    private void LoadProjects()
    {
        try
        {
            using var conn = Db.Open();
            using var cmd = new NpgsqlCommand("SELECT project_name FROM project ORDER BY id_project", conn);
            using var reader = cmd.ExecuteReader();
            cmbProject.Items.Clear();
            while (reader.Read())
                cmbProject.Items.Add(reader.GetString(0));
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void LoadGrid()
    {
        try
        {
            grid.DataSource = DeveloperRepository.GetAll();

            SetHeader("id_dev", "ID");
            SetHeader("dev_name", "Developer");
            SetHeader("project_name", "Project");
            SetHeader("contract_status", "Contract Status");
            SetHeader("features_completed", "Features Done");
            SetHeader("bug_count", "Bug Count");
            if (grid.Columns["id_dev"] != null) grid.Columns["id_dev"].FillWeight = 30;

            grid.ClearSelection();
            selectedId = null;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SetHeader(string column, string text)
    {
        if (grid.Columns[column] != null) grid.Columns[column].HeaderText = text;
    }

    private void FillFormFromGrid()
    {
        if (grid.SelectedRows.Count == 0) { selectedId = null; return; }

        var row = grid.SelectedRows[0];
        selectedId = Convert.ToInt32(row.Cells["id_dev"].Value);
        txtName.Text = row.Cells["dev_name"].Value?.ToString() ?? "";
        cmbProject.SelectedIndex = cmbProject.FindStringExact(row.Cells["project_name"].Value?.ToString() ?? "");
        cmbStatus.SelectedIndex = cmbStatus.FindStringExact(row.Cells["contract_status"].Value?.ToString() ?? "");
        numFeatures.Value = Convert.ToDecimal(row.Cells["features_completed"].Value);
        numBugs.Value = Convert.ToDecimal(row.Cells["bug_count"].Value);
    }

    private void ClearForm()
    {
        txtName.Clear();
        cmbProject.SelectedIndex = -1;
        cmbStatus.SelectedIndex = -1;
        numFeatures.Value = 0;
        numBugs.Value = 0;
        selectedId = null;
    }

    // ---------- Button actions ----------

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Please enter the developer name.", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (cmbProject.SelectedIndex < 0)
        {
            MessageBox.Show("Please select a project.", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (cmbStatus.SelectedIndex < 0)
        {
            MessageBox.Show("Please select a contract status.", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private Developer? BuildDeveloperFromForm()
    {
        try
        {
            return new Developer(selectedId ?? 0, txtName.Text, cmbStatus.Text,
                                 (int)numFeatures.Value, (int)numBugs.Value);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
    }

    private void InsertDeveloper()
    {
        if (!ValidateForm()) return;
        var dev = BuildDeveloperFromForm();
        if (dev == null) return;

        Execute(() => DeveloperRepository.Insert(dev, cmbProject.Text), "Developer added.");
    }

    private void UpdateDeveloper()
    {
        if (selectedId == null)
        {
            MessageBox.Show("Select a row in the list first.", "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateForm()) return;
        var dev = BuildDeveloperFromForm();
        if (dev == null) return;

        Execute(() => DeveloperRepository.Update(dev, cmbProject.Text), "Developer updated.");
    }

    private void DeleteDeveloper()
    {
        if (selectedId == null)
        {
            MessageBox.Show("Select a row in the list first.", "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"Delete developer \"{txtName.Text}\" and all their project assignments?",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        int id = selectedId.Value;
        Execute(() => DeveloperRepository.Delete(id), "Developer deleted.");
    }

    private void Execute(Action action, string successMessage)
    {
        try
        {
            action();
            MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGrid();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
