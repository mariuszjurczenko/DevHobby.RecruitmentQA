namespace DevHobby.RecruitmentQA;

public class DatabaseConnection : IDisposable
{
    private bool _disposed = false;
    private readonly string _connectionString;

    public DatabaseConnection(string connectionString)
    {
        _connectionString = connectionString;
        Console.WriteLine($"[DB] Connection opened: {connectionString[..20]}...");
    }

    public void ExecuteQuery(string sql)
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(DatabaseConnection));
        Console.WriteLine($"[DB] Executing: {sql}");
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this); // Nie potrzeba finalizatora gdy Dispose wywołany
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            // Zwolnij zasoby zarządzane
            Console.WriteLine("[DB] Connection closed.");
        }

        // Zwolnij zasoby niezarządzane (handles, native memory)
        _disposed = true;
    }
}

// USING STATEMENT — automatyczne Dispose 
public class UsingDemo
{
    public void ProperResourceUsage()
    {
        // using statement — Dispose wywołane automatycznie
        // Nawet jeśli wyjątek! Finally gwarantuje zwolnienie.
        using var conn = new DatabaseConnection("Server=localhost;...");
        conn.ExecuteQuery("SELECT * FROM Orders");
        // Dispose wywoła się tutaj (koniec scope)

        // Klasyczna forma (starsza):
        using (var conn2 = new DatabaseConnection("Server=localhost;..."))
        {
            conn2.ExecuteQuery("SELECT * FROM Products");
        } // Dispose tutaj

        // BEZ using — connection leak!
        var badConn = new DatabaseConnection("Server=localhost;...");
        badConn.ExecuteQuery("SELECT 1");
        // Dispose NIGDY nie wywoła się (chyba że przez finalizator — za późno)
    }
}

// IAsyncDisposable — dla async cleanup (C# 8+)
public class AsyncDatabaseConnection : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(10); // Async cleanup
        Console.WriteLine("[DB] Async connection closed.");
    }
}

public class AsyncUsingDemo
{
    public async Task Demo()
    {
        await using var conn = new AsyncDatabaseConnection();
        // ... użycie ...
    } // DisposeAsync wywołany automatycznie
}
