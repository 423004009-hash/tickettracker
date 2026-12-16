using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TicketTracker;

public sealed record TicketRecord(
    int TicketId,
    string Title,
    string Category,
    string Priority,
    string Status,
    string CreatedBy,
    string CreatedAt);

public sealed record TicketStepRecord(
    int StepId,
    int TicketId,
    int StepOrder,
    string StepDescription,
    bool IsCompleted);

public static class AppPaths
{
    public const string AppFolderName = "TicketTracker";

    public static string GetAppDataDirectory()
    {
        string baseDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string appDir = Path.Combine(baseDir, AppFolderName);
        Directory.CreateDirectory(appDir);
        return appDir;
    }

    public static string DatabasePath => Path.Combine(GetAppDataDirectory(), "ticket_tracker.db");
    public static string SettingsPath => Path.Combine(GetAppDataDirectory(), "last_filter.txt");
    public static string LogPath => Path.Combine(GetAppDataDirectory(), "app.log");
}

public sealed class AppLogger
{
    private readonly object _lock = new();

    public void Log(string level, string message)
    {
        try
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz");
            string version = Application.ProductVersion;
            string cleanMsg = (message ?? string.Empty).Replace("\r", " ").Replace("\n", " ");
            string line = $"{timestamp} | {level} | v{version} | {cleanMsg}{Environment.NewLine}";

            lock (_lock)
            {
                AppPaths.GetAppDataDirectory();
                File.AppendAllText(AppPaths.LogPath, line, Encoding.UTF8);
            }
        }
        catch
        {
            // Never crash on logging failure
        }
    }
}

public sealed class SettingsStore
{
    private readonly AppLogger _logger;

    public SettingsStore(AppLogger logger) => _logger = logger;

    public bool TrySaveLastFilter(string filter)
    {
        try
        {
            AppPaths.GetAppDataDirectory();
            File.WriteAllText(AppPaths.SettingsPath, filter ?? "All", Encoding.UTF8);
            return true;
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Log("ERROR", $"UnauthorizedAccessException saving filter: {ex.Message}");
            MessageBox.Show("Permission denied while saving your filter preference.", "File Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        catch (IOException ex)
        {
            _logger.Log("ERROR", $"IOException saving filter: {ex.Message}");
            MessageBox.Show("Could not save your filter preference due to a file error.", "File Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }

    public string LoadLastFilter()
    {
        try
        {
            if (!File.Exists(AppPaths.SettingsPath))
                return "All";

            string value = File.ReadAllText(AppPaths.SettingsPath, Encoding.UTF8).Trim();
            return string.IsNullOrEmpty(value) ? "All" : value;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
        {
            _logger.Log("WARN", $"Failed reading saved filter: {ex.Message}");
            return "All";
        }
    }
}

public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600_000;

    public static (byte[] Salt, byte[] Hash) CreateHash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return (salt, hash);
    }

    public static bool Verify(string password, byte[] salt, byte[] expectedHash)
    {
        if (salt.Length == 0 || expectedHash.Length == 0)
            return false;

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, expectedHash.Length);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}

public sealed class TicketRepository
{
    private readonly string _connectionString;

    public TicketRepository()
    {
        AppPaths.GetAppDataDirectory();
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = AppPaths.DatabasePath,
            ForeignKeys = true
        }.ToString();
    }

    public async Task InitializeDatabaseAsync()
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                UserId      INTEGER PRIMARY KEY AUTOINCREMENT,
                Username    TEXT    NOT NULL UNIQUE,
                Salt        BLOB    NOT NULL,
                Hash        BLOB    NOT NULL,
                CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now'))
            );

            CREATE TABLE IF NOT EXISTS Tickets (
                TicketId    INTEGER PRIMARY KEY AUTOINCREMENT,
                Title       TEXT    NOT NULL,
                Category    TEXT    NOT NULL,
                Priority    TEXT    NOT NULL,
                Status      TEXT    NOT NULL DEFAULT 'Open',
                CreatedBy   TEXT    NOT NULL,
                CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now'))
            );

            CREATE TABLE IF NOT EXISTS TicketSteps (
                StepId          INTEGER PRIMARY KEY AUTOINCREMENT,
                TicketId        INTEGER NOT NULL,
                StepOrder       INTEGER NOT NULL,
                StepDescription TEXT    NOT NULL,
                IsCompleted     INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE
            );
            """;
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> RegisterUserAsync(string username, string password)
    {
        var (salt, hash) = PasswordHasher.CreateHash(password);

        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var checkCmd = conn.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @Username;";
        checkCmd.Parameters.AddWithValue("@Username", username);
        long exists = (long)(await checkCmd.ExecuteScalarAsync() ?? 0L);
        if (exists > 0)
            return false;

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Users (Username, Salt, Hash)
            VALUES (@Username, @Salt, @Hash);
            """;
        cmd.Parameters.AddWithValue("@Username", username);
        cmd.Parameters.AddWithValue("@Salt", salt);
        cmd.Parameters.AddWithValue("@Hash", hash);

        await cmd.ExecuteNonQueryAsync();
        return true;
    }

    public async Task<bool> VerifyLoginAsync(string username, string password)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Salt, Hash FROM Users WHERE Username = @Username;";
        cmd.Parameters.AddWithValue("@Username", username);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return false;

        byte[] salt = (byte[])reader["Salt"];
        byte[] hash = (byte[])reader["Hash"];
        return PasswordHasher.Verify(password, salt, hash);
    }

    public async Task<int> AddTicketWithDefaultStepsAsync(
        string title, string category, string priority, string createdBy, IReadOnlyList<string> steps)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync();

        await using var ticketCmd = conn.CreateCommand();
        ticketCmd.Transaction = tx;
        ticketCmd.CommandText = """
            INSERT INTO Tickets (Title, Category, Priority, Status, CreatedBy)
            VALUES (@Title, @Category, @Priority, 'Open', @CreatedBy);
            SELECT last_insert_rowid();
            """;
        ticketCmd.Parameters.AddWithValue("@Title", title);
        ticketCmd.Parameters.AddWithValue("@Category", category);
        ticketCmd.Parameters.AddWithValue("@Priority", priority);
        ticketCmd.Parameters.AddWithValue("@CreatedBy", createdBy);

        int ticketId = Convert.ToInt32(await ticketCmd.ExecuteScalarAsync());

        for (int i = 0; i < steps.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(steps[i]))
                continue;

            await using var stepCmd = conn.CreateCommand();
            stepCmd.Transaction = tx;
            stepCmd.CommandText = """
                INSERT INTO TicketSteps (TicketId, StepOrder, StepDescription, IsCompleted)
                VALUES (@TicketId, @StepOrder, @StepDescription, 0);
                """;
            stepCmd.Parameters.AddWithValue("@TicketId", ticketId);
            stepCmd.Parameters.AddWithValue("@StepOrder", i + 1);
            stepCmd.Parameters.AddWithValue("@StepDescription", steps[i].Trim());
            await stepCmd.ExecuteNonQueryAsync();
        }

        await tx.CommitAsync();
        return ticketId;
    }

    public async Task<List<TicketRecord>> GetTicketsAsync(string statusFilter)
    {
        var results = new List<TicketRecord>();
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        if (string.Equals(statusFilter, "All", StringComparison.OrdinalIgnoreCase))
        {
            cmd.CommandText = """
                SELECT TicketId, Title, Category, Priority, Status, CreatedBy, CreatedAt
                FROM Tickets
                ORDER BY TicketId DESC;
                """;
        }
        else
        {
            cmd.CommandText = """
                SELECT TicketId, Title, Category, Priority, Status, CreatedBy, CreatedAt
                FROM Tickets
                WHERE Status = @Status
                ORDER BY TicketId DESC;
                """;
            cmd.Parameters.AddWithValue("@Status", statusFilter);
        }

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new TicketRecord(
                Convert.ToInt32(reader["TicketId"]),
                reader["Title"].ToString() ?? string.Empty,
                reader["Category"].ToString() ?? string.Empty,
                reader["Priority"].ToString() ?? string.Empty,
                reader["Status"].ToString() ?? string.Empty,
                reader["CreatedBy"].ToString() ?? string.Empty,
                reader["CreatedAt"].ToString() ?? string.Empty));
        }

        return results;
    }

    public async Task<List<TicketStepRecord>> GetStepsForTicketAsync(int ticketId)
    {
        var steps = new List<TicketStepRecord>();
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT StepId, TicketId, StepOrder, StepDescription, IsCompleted
            FROM TicketSteps
            WHERE TicketId = @TicketId
            ORDER BY StepOrder ASC;
            """;
        cmd.Parameters.AddWithValue("@TicketId", ticketId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            steps.Add(new TicketStepRecord(
                Convert.ToInt32(reader["StepId"]),
                Convert.ToInt32(reader["TicketId"]),
                Convert.ToInt32(reader["StepOrder"]),
                reader["StepDescription"].ToString() ?? string.Empty,
                Convert.ToInt32(reader["IsCompleted"]) == 1));
        }

        return steps;
    }

    public async Task SetStepCompletedAsync(int stepId, bool isCompleted)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE TicketSteps SET IsCompleted = @IsCompleted WHERE StepId = @StepId;";
        cmd.Parameters.AddWithValue("@IsCompleted", isCompleted ? 1 : 0);
        cmd.Parameters.AddWithValue("@StepId", stepId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateTicketStatusAsync(int ticketId, string newStatus)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Tickets SET Status = @Status WHERE TicketId = @TicketId;";
        cmd.Parameters.AddWithValue("@Status", newStatus);
        cmd.Parameters.AddWithValue("@TicketId", ticketId);
        await cmd.ExecuteNonQueryAsync();
    }
}

public static class CsvReportExporter
{
    public static void ExportTickets(string filePath, IEnumerable<TicketRecord> tickets)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"\"Ticket & Action-Step Summary Report\",\"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}\"");
        sb.AppendLine("TicketId,Title,Category,Priority,Status,CreatedBy,CreatedAt");

        foreach (var t in tickets)
        {
            sb.Append(t.TicketId).Append(',');
            sb.Append(Quote(t.Title)).Append(',');
            sb.Append(Quote(t.Category)).Append(',');
            sb.Append(Quote(t.Priority)).Append(',');
            sb.Append(Quote(t.Status)).Append(',');
            sb.Append(Quote(t.CreatedBy)).Append(',');
            sb.AppendLine(Quote(t.CreatedAt));
        }

        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Quote(string? value)
    {
        string text = value ?? string.Empty;
        return $"\"\"{text.Replace("\"", "\"\"")}\"\"";
    }
}
