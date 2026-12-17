using SQLite;

namespace ReciclaApp.Offline;

// Infraestructura local. No ejecuta solicitudes HTTP ni restaura sesiones.
public sealed class OfflineStore : IAsyncDisposable
{
    private readonly SQLiteAsyncConnection _db;
    private readonly Lazy<Task> _initialization;

    public OfflineStore(string databasePath)
    {
        _db = new SQLiteAsyncConnection(databasePath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);
        _initialization = new Lazy<Task>(InitializeCoreAsync);
    }

    public Task InitializeAsync() => _initialization.Value;

    private async Task InitializeCoreAsync()
    {
        await _db.RunInTransactionAsync(connection =>
        {
            var version = connection.ExecuteScalar<int>("PRAGMA user_version");
            if (version > 1)
                throw new InvalidOperationException("Versión local de GIRA no compatible.");
            if (version == 0)
            {
                connection.CreateTable<LocalRecord>();
                connection.CreateTable<PendingOperation>();
                connection.CreateTable<CachedMaster>();
                connection.Execute("PRAGMA user_version = 1");
            }
        });
    }

    // El registro y su operación pendiente se guardan en una sola transacción.
    public async Task SaveAndEnqueueAsync(LocalRecord record, PendingOperation operation)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(operation);
        if (record.Id == Guid.Empty || operation.Id == Guid.Empty ||
            operation.RecordId != record.Id || string.IsNullOrWhiteSpace(record.Kind) ||
            string.IsNullOrWhiteSpace(operation.Kind) ||
            string.IsNullOrWhiteSpace(record.PayloadJson) ||
            string.IsNullOrWhiteSpace(operation.PayloadJson))
            throw new ArgumentException("Registro u operación local inválidos.");

        await InitializeAsync();
        await _db.RunInTransactionAsync(connection =>
        {
            connection.InsertOrReplace(record);
            // Insert (no replace) evita sobrescribir una operación previamente encolada.
            connection.Insert(operation);
        });
    }

    public async Task<LocalRecord?> FindRecordAsync(Guid id)
    {
        await InitializeAsync();
        return await _db.FindAsync<LocalRecord>(id);
    }

    public async Task<List<PendingOperation>> ListPendingAsync()
    {
        await InitializeAsync();
        return await _db.Table<PendingOperation>()
            .Where(x => x.State == "Pending" || x.State == "Error")
            .OrderBy(x => x.CreatedUtcTicks).ToListAsync();
    }

    public async Task SaveMasterAsync(CachedMaster master)
    {
        ArgumentNullException.ThrowIfNull(master);
        if (string.IsNullOrWhiteSpace(master.Key) || string.IsNullOrWhiteSpace(master.PayloadJson))
            throw new ArgumentException("Maestro local inválido.");
        await InitializeAsync();
        await _db.InsertOrReplaceAsync(master);
    }

    public async Task<CachedMaster?> FindMasterAsync(string key)
    {
        await InitializeAsync();
        return await _db.FindAsync<CachedMaster>(key);
    }

    public async ValueTask DisposeAsync()
    {
        if (_initialization.IsValueCreated)
        {
            try { await _initialization.Value; }
            finally { await _db.CloseAsync(); }
        }
    }
}

[Table("local_records")]
public sealed class LocalRecord
{
    [PrimaryKey] public Guid Id { get; set; }
    public string Kind { get; set; } = "";
    public string PayloadJson { get; set; } = "";
    public long UpdatedUtcTicks { get; set; } = DateTime.UtcNow.Ticks;
}

[Table("pending_operations")]
public sealed class PendingOperation
{
    [PrimaryKey] public Guid Id { get; set; }
    [Indexed] public Guid RecordId { get; set; }
    public string Kind { get; set; } = "";
    public string PayloadJson { get; set; } = "";
    public string State { get; set; } = "Pending";
    public long CreatedUtcTicks { get; set; } = DateTime.UtcNow.Ticks;
    public int Attempts { get; set; }
    public string? LastError { get; set; }
}

[Table("cached_masters")]
public sealed class CachedMaster
{
    [PrimaryKey] public string Key { get; set; } = "";
    public string PayloadJson { get; set; } = "";
    public long DownloadedUtcTicks { get; set; } = DateTime.UtcNow.Ticks;
}
