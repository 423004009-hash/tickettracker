using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TicketTracker;

public partial class MainForm : Form
{
    private readonly string _currentUser;
    private readonly TicketRepository _repo;
    private readonly AppLogger _logger;
    private readonly SettingsStore _settings;
    private List<TicketRecord> _currentTickets = [];
    private List<TicketStepRecord> _currentSteps = [];
    private bool _isLoadingUi;

    public MainForm(string signedInUser, TicketRepository repo, AppLogger logger)
    {
        InitializeComponent();
        _currentUser = signedInUser;
        _repo = repo;
        _logger = logger;
        _settings = new SettingsStore(logger);

        lblSignedInUser.Text = $"Signed in as: {_currentUser}";
        lblVersion.Text = $"Version: {Application.ProductVersion}";
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        _isLoadingUi = true;
        cmbCategory.Items.AddRange(["Hardware", "Network", "Software", "Access"]);
        cmbCategory.SelectedIndex = 0;

        cmbPriority.Items.AddRange(["Low", "Medium", "High"]);
        cmbPriority.SelectedIndex = 1;

        cmbStatusFilter.Items.AddRange(["All", "Open", "In Progress", "Resolved"]);
        string savedFilter = _settings.LoadLastFilter();
        cmbStatusFilter.SelectedItem = cmbStatusFilter.Items.Contains(savedFilter) ? savedFilter : "All";
        _isLoadingUi = false;

        await RefreshTicketsAsync();
    }

    private async void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isLoadingUi)
            return;

        string selectedFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
        _settings.TrySaveLastFilter(selectedFilter);
        await RefreshTicketsAsync();
    }

    private async void btnAddTicket_Click(object sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        if (string.IsNullOrEmpty(title))
        {
            MessageBox.Show("Please enter a ticket title.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string category = cmbCategory.SelectedItem?.ToString() ?? "Software";
        string priority = cmbPriority.SelectedItem?.ToString() ?? "Medium";
        var steps = txtSteps.Lines
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrEmpty(line))
            .ToList();

        if (steps.Count == 0)
            steps.Add("Investigate and resolve reported issue");

        try
        {
            await _repo.AddTicketWithDefaultStepsAsync(title, category, priority, _currentUser, steps);
            txtTitle.Clear();
            txtSteps.Clear();
            await RefreshTicketsAsync();
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Failed adding ticket '{title}': {ex.Message}");
            MessageBox.Show("Could not save the ticket.", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void dgvTickets_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvTickets.CurrentRow?.DataBoundItem is not TicketRecord selected)
        {
            clbSteps.Items.Clear();
            return;
        }

        await LoadStepsAsync(selected.TicketId);
    }

    private async void clbSteps_ItemCheck(object sender, ItemCheckEventArgs e)
    {
        if (_isLoadingUi || e.Index < 0 || e.Index >= _currentSteps.Count)
            return;

        var step = _currentSteps[e.Index];
        bool nextChecked = e.NewValue == CheckState.Checked;

        try
        {
            await _repo.SetStepCompletedAsync(step.StepId, nextChecked);
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Failed updating step {step.StepId}: {ex.Message}");
            MessageBox.Show("Could not update step status.", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnMarkResolved_Click(object sender, EventArgs e)
    {
        if (dgvTickets.CurrentRow?.DataBoundItem is not TicketRecord selected)
            return;

        try
        {
            await _repo.UpdateTicketStatusAsync(selected.TicketId, "Resolved");
            await RefreshTicketsAsync();
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Failed resolving ticket {selected.TicketId}: {ex.Message}");
            MessageBox.Show("Could not update ticket status.", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnExportCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"TicketReport_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            CsvReportExporter.ExportTickets(dialog.FileName, _currentTickets);
            _logger.Log("INFO", $"Exported {_currentTickets.Count} tickets to CSV by '{_currentUser}'.");
            MessageBox.Show("CSV report exported successfully.", "Export Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
        {
            _logger.Log("ERROR", $"CSV export failed: {ex.Message}");
            MessageBox.Show("Could not write the CSV report. Close the file if it is open in Excel.",
                "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async System.Threading.Tasks.Task RefreshTicketsAsync()
    {
        string filter = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
        try
        {
            _currentTickets = await _repo.GetTicketsAsync(filter);
            dgvTickets.DataSource = null;
            dgvTickets.DataSource = _currentTickets;
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Failed loading tickets: {ex.Message}");
            MessageBox.Show("Unable to load tickets from the database.", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async System.Threading.Tasks.Task LoadStepsAsync(int ticketId)
    {
        _isLoadingUi = true;
        try
        {
            _currentSteps = await _repo.GetStepsForTicketAsync(ticketId);
            clbSteps.Items.Clear();
            foreach (var step in _currentSteps)
            {
                clbSteps.Items.Add($"{step.StepOrder}. {step.StepDescription}", step.IsCompleted);
            }
        }
        catch (Exception ex)
        {
            _logger.Log("ERROR", $"Failed loading steps for ticket {ticketId}: {ex.Message}");
        }
        finally
        {
            _isLoadingUi = false;
        }
    }
}
