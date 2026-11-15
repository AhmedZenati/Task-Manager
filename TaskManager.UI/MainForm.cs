using TaskManager.BLL;

namespace TaskManager.UI;

public class MainForm : Form
{
    private readonly TaskService _service = new TaskService();

    private TextBox txtTitle = new TextBox();
    private TextBox txtDescription = new TextBox();
    private DateTimePicker dtpDue = new DateTimePicker();
    private Button btnAdd = new Button();
    private Button btnUpdate = new Button();
    private Button btnDelete = new Button();
    private Button btnDone = new Button();
    private ComboBox cboSort = new ComboBox();
    private DataGridView grid = new DataGridView();

    public MainForm()
    {
        Text = "Task Manager";
        Width = 720;
        Height = 500;
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
        LoadTasks();
    }

    private void BuildUi()
    {
        var panel = new Panel();
        panel.Dock = DockStyle.Top;
        panel.Height = 140;

        var lblTitle = new Label { Text = "Title", Left = 10, Top = 12, Width = 60 };
        var lblDesc = new Label { Text = "Description", Left = 10, Top = 42, Width = 60 };
        var lblDue = new Label { Text = "Due date", Left = 10, Top = 72, Width = 60 };
        var lblSort = new Label { Text = "Sort by", Left = 400, Top = 106, Width = 50 };

        txtTitle.SetBounds(80, 8, 250, 23);
        txtDescription.SetBounds(80, 38, 400, 23);
        dtpDue.SetBounds(80, 68, 150, 23);
        dtpDue.ShowCheckBox = true;
        dtpDue.Checked = false;

        btnAdd.Text = "Add";
        btnAdd.SetBounds(10, 100, 80, 28);
        btnAdd.Click += btnAdd_Click;

        btnUpdate.Text = "Update";
        btnUpdate.SetBounds(100, 100, 80, 28);
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Text = "Delete";
        btnDelete.SetBounds(190, 100, 80, 28);
        btnDelete.Click += btnDelete_Click;

        btnDone.Text = "Toggle Done";
        btnDone.SetBounds(280, 100, 100, 28);
        btnDone.Click += btnDone_Click;

        // Strategy: the user picks which sorting strategy to use
        cboSort.SetBounds(455, 102, 130, 23);
        cboSort.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSort.DisplayMember = "Name";
        cboSort.Items.Add(new SortByDueDate());
        cboSort.Items.Add(new SortByTitle());
        cboSort.Items.Add(new SortByStatus());
        cboSort.SelectedIndex = 0;
        cboSort.SelectedIndexChanged += cboSort_SelectedIndexChanged;

        panel.Controls.AddRange(new Control[]
        {
            lblTitle, lblDesc, lblDue, lblSort,
            txtTitle, txtDescription, dtpDue,
            btnAdd, btnUpdate, btnDelete, btnDone, cboSort
        });

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionChanged += grid_SelectionChanged;

        Controls.Add(grid);    // Fill control first
        Controls.Add(panel);
    }

    private void LoadTasks()
    {
        var strategy = (ITaskSortStrategy)cboSort.SelectedItem!;
        grid.DataSource = _service.GetAll(strategy);
        if (grid.Columns["Id"] != null)
            grid.Columns["Id"].Visible = false;
    }

    private TaskItem? GetSelected()
    {
        if (grid.CurrentRow == null) return null;
        return grid.CurrentRow.DataBoundItem as TaskItem;
    }

    private DateTime? GetDue()
    {
        if (dtpDue.Checked) return dtpDue.Value.Date;
        return null;
    }

    private void ClearInputs()
    {
        txtTitle.Clear();
        txtDescription.Clear();
        dtpDue.Checked = false;
    }

    private void cboSort_SelectedIndexChanged(object? sender, EventArgs e)
    {
        LoadTasks();
    }

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        var t = GetSelected();
        if (t == null) return;

        txtTitle.Text = t.Title;
        txtDescription.Text = t.Description;
        if (t.DueDate.HasValue)
        {
            dtpDue.Value = t.DueDate.Value;
            dtpDue.Checked = true;
        }
        else
        {
            dtpDue.Checked = false;
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var result = _service.Add(txtTitle.Text, txtDescription.Text, GetDue());
        if (!result.Success)
        {
            MessageBox.Show(result.Message);
            return;
        }
        ClearInputs();
        LoadTasks();
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        var t = GetSelected();
        if (t == null) return;

        t.Title = txtTitle.Text;
        t.Description = txtDescription.Text;
        t.DueDate = GetDue();

        var result = _service.Update(t);
        if (!result.Success)
        {
            MessageBox.Show(result.Message);
            return;
        }
        LoadTasks();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var t = GetSelected();
        if (t == null) return;

        _service.Delete(t.Id);
        LoadTasks();
    }

    private void btnDone_Click(object? sender, EventArgs e)
    {
        var t = GetSelected();
        if (t == null) return;

        t.IsDone = !t.IsDone;
        _service.Update(t);
        LoadTasks();
    }
}
