using System;
using System.Windows.Forms;

namespace TicketTracker;

public partial class LoginForm : Form
{
    private readonly TicketRepository _repo;
    private readonly AppLogger _logger;

    public string AuthenticatedUser { get; private set; } = string.Empty;

    public LoginForm(TicketRepository repo, AppLogger logger)
    {
        InitializeComponent();
        _repo = repo;
        _logger = logger;
        AcceptButton = btnLogin;
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        string user = txtUsername.Text.Trim();
        string pass = txtPassword.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            MessageBox.Show("Invalid username or password.", "Sign In",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ToggleButtons(false);
        try
        {
            bool valid = await _repo.VerifyLoginAsync(user, pass);
            if (!valid)
            {
                _logger.Log("WARN", $"Failed login attempt for username '{user}'.");
                MessageBox.Show("Invalid username or password.", "Sign In",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            AuthenticatedUser = user;
            _logger.Log("INFO", $"Successful login for '{user}'.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Login exception for '{user}': {ex.GetType().Name}");
            MessageBox.Show("An error occurred while signing in.", "Sign In Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ToggleButtons(true);
        }
    }

    private async void btnRegister_Click(object sender, EventArgs e)
    {
        string user = txtUsername.Text.Trim();
        string pass = txtPassword.Text;

        if (user.Length < 3 || pass.Length < 8)
        {
            MessageBox.Show("Username must be at least 3 characters and password at least 8 characters.",
                "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ToggleButtons(false);
        try
        {
            bool created = await _repo.RegisterUserAsync(user, pass);
            if (!created)
            {
                MessageBox.Show("That username is already taken.", "Create Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _logger.Log("INFO", $"New user account registered: '{user}'.");
            MessageBox.Show("Account created. You can now sign in.", "Create Account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtPassword.Clear();
            txtPassword.Focus();
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Registration failed for '{user}': {ex.Message}");
            MessageBox.Show("Could not create account.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ToggleButtons(true);
        }
    }

    private void ToggleButtons(bool enabled)
    {
        btnLogin.Enabled = enabled;
        btnRegister.Enabled = enabled;
    }
}
