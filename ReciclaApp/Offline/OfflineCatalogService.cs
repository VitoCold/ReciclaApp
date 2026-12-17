using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Networking;
using Recicla.Shared.Contracts;
using Recicla.Shared.Services;
using ReciclaApp.Services;

namespace ReciclaApp.Offline;

public sealed record CatalogSnapshot(CatalogosInicialDto Data, bool FromCache, DateTime DownloadedUtc);

public sealed class OfflineCatalogService(
    IReciclaApiClient api,
    IAuthSessionService session,
    OfflineStoreFactory stores,
    ILogger<OfflineCatalogService> logger)
{
    private const string CacheKey = "catalogos-iniciales-v1";
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<CatalogSnapshot> GetAsync()
    {
        await _gate.WaitAsync();
        try
        {
            var userId = session.CurrentUser?.UsuarioId
                ?? throw new InvalidOperationException("Inicia sesión para consultar los maestros.");
            await using var store = stores.ForUser(userId);
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                try
                {
                    var data = await api.ObtenerCatalogosAsync();
                    EnsureUser(userId);
                    var now = DateTime.UtcNow;
                    try
                    {
                        await store.SaveMasterAsync(new CachedMaster
                        {
                            Key = CacheKey,
                            PayloadJson = JsonSerializer.Serialize(data),
                            DownloadedUtcTicks = now.Ticks
                        });
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "No se pudieron almacenar los maestros localmente.");
                    }
                    EnsureUser(userId);
                    return new CatalogSnapshot(data, false, now);
                }
                catch (HttpRequestException ex) when (ex.StatusCode is null ||
                    ex.StatusCode == HttpStatusCode.RequestTimeout ||
                    ex.StatusCode == HttpStatusCode.BadGateway ||
                    ex.StatusCode == HttpStatusCode.ServiceUnavailable ||
                    ex.StatusCode == HttpStatusCode.GatewayTimeout)
                {
                    logger.LogWarning(ex, "API no disponible; consultando maestros locales.");
                }
                catch (TaskCanceledException ex)
                {
                    logger.LogWarning(ex, "Consulta de maestros agotó el tiempo de espera.");
                }
            }

            EnsureUser(userId);
            var cached = await store.FindMasterAsync(CacheKey);
            EnsureUser(userId);
            if (cached is null)
                throw new InvalidOperationException("No hay maestros descargados. Conéctate a internet e inténtalo nuevamente.");

            var snapshot = JsonSerializer.Deserialize<CatalogosInicialDto>(cached.PayloadJson)
                ?? throw new InvalidOperationException("Maestros locales inválidos. Actualízalos con internet.");
            return new CatalogSnapshot(snapshot, true, new DateTime(cached.DownloadedUtcTicks, DateTimeKind.Utc));
        }
        finally { _gate.Release(); }
    }

    private void EnsureUser(Guid userId)
    {
        if (session.CurrentUser?.UsuarioId != userId)
            throw new InvalidOperationException("La sesión cambió durante la consulta de maestros.");
    }
}
