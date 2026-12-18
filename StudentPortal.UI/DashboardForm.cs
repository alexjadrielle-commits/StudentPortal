namespace StudentPortal.UI;

public class DashboardForm : Form
{
    private readonly string _username;
    private readonly string _role;

    public DashboardForm(string username, string role)
    {
        _username = username;
        _role = role;
        Text = "Student Portal | Dashboard";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(244, 247, 251);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 235, BackColor = Color.FromArgb(25, 57, 91) };
        var brand = new Label { Text = "STUDENT\nPORTAL", ForeColor = Color.White,
            Font = new Font("Segoe UI", 19, FontStyle.Bold), Location = new Point(25, 30),
            Size = new Size(190, 75) };
        var welcome = new Label { Text = $"Welcome, {_username}\nRole: {_role}",
            ForeColor = Color.WhiteSmoke, Font = new Font("Segoe UI", 10),
            Location = new Point(25, 125), Size = new Size(190, 50) };
        var students = MakeNavButton("Student Management", 205);
        students.Click += (_, _) => new StudentsForm().ShowDialog(this);
        var logout = MakeNavButton("Logout", 270);
        logout.Click += (_, _) => Close();
        sidebar.Controls.AddRange(new Control[] { brand, welcome, students, logout });

        var heading = new Label { Text = "Dashboard", Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 57, 91), Location = new Point(280, 45), AutoSize = true };
        var description = new Label { Text = "Student Information and Academic Management System",
            Font = new Font("Segoe UI", 11), ForeColor = Color.DimGray,
            Location = new Point(285, 95), AutoSize = true };
        var card = new Panel { Location = new Point(285, 155), Size = new Size(520, 165),
            BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        card.Controls.Add(new Label { Text = "Welcome to Student Portal",
            Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(25, 57, 91),
            Location = new Point(25, 25), AutoSize = true });
        card.Controls.Add(new Label { Text = "Use the navigation menu to manage student records.\nMore modules will be added as the project progresses.",
            Font = new Font("Segoe UI", 10), ForeColor = Color.DimGray,
            Location = new Point(27, 75), Size = new Size(450, 55) });

        Controls.AddRange(new Control[] { sidebar, heading, description, card });
    }

    private static Button MakeNavButton(string text, int y)
    {
        var button = new Button { Text = text, Location = new Point(15, y), Size = new Size(205, 45),
            FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(36, 76, 115),
            Font = new Font("Segoe UI", 10), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0),
            Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
