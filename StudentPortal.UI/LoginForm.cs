using StudentPortal.BLL;

namespace StudentPortal.UI;

public class LoginForm : Form
{
    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly AuthService authService = new();

    public LoginForm()
    {
        Text = "Student Portal | Login";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(480, 390);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(244, 247, 251);

        var title = new Label { Text = "STUDENT PORTAL", Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 57, 91), AutoSize = true, Location = new Point(95, 35) };
        var subtitle = new Label { Text = "Sign in to continue", Font = new Font("Segoe UI", 10),
            ForeColor = Color.DimGray, AutoSize = true, Location = new Point(165, 80) };

        AddLabel("Username", 65, 130);
        txtUsername.SetBounds(65, 155, 330, 34);
        StyleInput(txtUsername);
        AddLabel("Password", 65, 205);
        txtPassword.SetBounds(65, 230, 330, 34);
        txtPassword.UseSystemPasswordChar = true;
        StyleInput(txtPassword);

        var login = new Button { Text = "LOGIN", Bounds = new Rectangle(65, 285, 330, 42),
            BackColor = Color.FromArgb(25, 57, 91), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        login.FlatAppearance.BorderSize = 0;
        login.Click += Login_Click;

        Controls.AddRange(new Control[] { title, subtitle, txtUsername, txtPassword, login });
        AcceptButton = login;
    }

    private void AddLabel(string text, int x, int y) =>
        Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });

    private static void StyleInput(TextBox box)
    {
        box.Font = new Font("Segoe UI", 10);
        box.BorderStyle = BorderStyle.FixedSingle;
    }

    private void Login_Click(object? sender, EventArgs e)
    {
        try
        {
            var user = authService.Login(txtUsername.Text, txtPassword.Text);
            if (user == null)
            {
                MessageBox.Show("Invalid username or password.", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hide();
            using var dashboard = new DashboardForm(user.Username, user.Role);
            dashboard.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unable to log in.\n\n" + ex.Message +
                "\n\nCheck that SQL Server is running and the database script has been executed.",
                "Connection / Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
