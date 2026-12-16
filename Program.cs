using System;
using System.Windows.Forms;

namespace TicketTracker;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var logger = new AppLogger();
        var repo = new TicketRepository();

        try
        {
            repo.InitializeDatabaseAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            logger.Log("ERROR", $"Database initialization failed: {ex.Message}");
            MessageBox.Show("Unable to initialize local database.", "Startup Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var loginForm = new LoginForm(repo, logger);
        if (loginForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(loginForm.AuthenticatedUser))
        {
            Application.Run(new MainForm(loginForm.AuthenticatedUser, repo, logger));
        }
    }
}
