using ReciclaApp.Offline;

var directory = Path.Combine(Path.GetTempPath(), "gira-offline-" + Guid.NewGuid());
Directory.CreateDirectory(directory);
var path = Path.Combine(directory, "test.db3");
var id = Guid.NewGuid();
var operationId = Guid.NewGuid();
try
{
    await using (var store = new OfflineStore(path))
    {
        await store.InitializeAsync();
        await store.SaveAndEnqueueAsync(
            new LocalRecord { Id = id, Kind = "Residuo", PayloadJson = "{\"lugar\":\"Taller\"}" },
            new PendingOperation { Id = operationId, RecordId = id, Kind = "Crear", PayloadJson = "{}" });
        await store.SaveMasterAsync(new CachedMaster { Key = "tipos", PayloadJson = "[]" });
        try
        {
            await store.SaveAndEnqueueAsync(
                new LocalRecord { Id = id, Kind = "Residuo", PayloadJson = "{}" },
                new PendingOperation { Id = operationId, RecordId = id, Kind = "Crear", PayloadJson = "{}" });
            throw new InvalidOperationException("Se aceptó una operación duplicada.");
        }
        catch (SQLite.SQLiteException) { }
    }
    await using (var reopened = new OfflineStore(path))
    {
        if ((await reopened.FindRecordAsync(id))?.PayloadJson != "{\"lugar\":\"Taller\"}")
            throw new InvalidOperationException("Falló persistencia o rollback.");
        if ((await reopened.ListPendingAsync()).Single().Id != operationId)
            throw new InvalidOperationException("Falló persistencia de cola.");
        if ((await reopened.FindMasterAsync("tipos"))?.PayloadJson != "[]")
            throw new InvalidOperationException("Falló persistencia de maestros.");
    }
    Console.WriteLine("OK: persistencia, reapertura, cola, maestros y rollback.");
}
finally
{
    Directory.Delete(directory, true);
}
