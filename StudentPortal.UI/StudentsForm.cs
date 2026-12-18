using StudentPortal.BLL;
using StudentPortal.Entities;

namespace StudentPortal.UI;

public class StudentsForm : Form
{
    private readonly StudentService service = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtSearch = new();
    private readonly TextBox txtNumber = new();
    private readonly TextBox txtFirst = new();
    private readonly TextBox txtLast = new();
    private readonly TextBox txtCourse = new();
    private readonly TextBox txtYear = new();
    private readonly TextBox txtEmail = new();

    public StudentsForm()
    {
        Text = "Student Management";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1100, 700);
        BackColor = Color.FromArgb(244, 247, 251);

        var title = new Label { Text = "Student Management", Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 57, 91), Location = new Point(25, 20), AutoSize = true };
        var searchLabel = new Label { Text = "Search:", Location = new Point(30, 85), AutoSize = true };
        txtSearch.SetBounds(95, 80, 270, 30);
        var search = MakeButton("Search", 380, 78, 100);
        search.Click += (_, _) => LoadStudents();
        var refresh = MakeButton("Refresh", 490, 78, 100);
        refresh.Click += (_, _) => { txtSearch.Clear(); LoadStudents(); };

        grid.SetBounds(30, 125, 1020, 260);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;

        var group = new GroupBox { Text = "Add New Student", Location = new Point(30, 405),
            Size = new Size(1020, 190), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        AddField(group, "Student Number", txtNumber, 20, 35);
        AddField(group, "First Name", txtFirst, 270, 35);
        AddField(group, "Last Name", txtLast, 520, 35);
        AddField(group, "Course", txtCourse, 20, 105);
        AddField(group, "Year Level", txtYear, 270, 105);
        AddField(group, "Email", txtEmail, 520, 105);
        var add = MakeButton("Add Student", 790, 45, 170);
        add.Click += Add_Click;
        var delete = MakeButton("Delete Selected", 790, 100, 170);
        delete.BackColor = Color.FromArgb(160, 55, 55);
        delete.Click += Delete_Click;
        group.Controls.AddRange(new Control[] { add, delete });

        Controls.AddRange(new Control[] { title, searchLabel, txtSearch, search, refresh, grid, group });
        Shown += (_, _) => LoadStudents();
    }

    private static void AddField(Control parent, string label, TextBox box, int x, int y)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true,
            Font = new Font("Segoe UI", 8, FontStyle.Regular) });
        box.SetBounds(x, y + 22, 220, 28);
        box.Font = new Font("Segoe UI", 9);
        parent.Controls.Add(box);
    }

    private static Button MakeButton(string text, int x, int y, int width)
    {
        var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, 36),
            BackColor = Color.FromArgb(25, 57, 91), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    private void LoadStudents()
    {
        try { grid.DataSource = service.GetStudents(txtSearch.Text); }
        catch (Exception ex) { MessageBox.Show("Could not load students. Check SQL Server setup.\n\n" + ex.Message); }
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        try
        {
            service.AddStudent(new Student { StudentNumber = txtNumber.Text, FirstName = txtFirst.Text,
                LastName = txtLast.Text, Course = txtCourse.Text, YearLevel = txtYear.Text, Email = txtEmail.Text });
            MessageBox.Show("Student added successfully.");
            foreach (var box in new[] { txtNumber, txtFirst, txtLast, txtCourse, txtYear, txtEmail }) box.Clear();
            LoadStudents();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to add student", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void Delete_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is not Student selected)
        {
            MessageBox.Show("Select a student from the table first.");
            return;
        }
        if (MessageBox.Show($"Delete {selected.FirstName} {selected.LastName}?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { service.DeleteStudent(selected.StudentId); LoadStudents(); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
}
