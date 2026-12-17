using System.Security.Cryptography;
using System.Text;
using Microsoft.Maui.Storage;
using ReciclaApp.Services;

namespace ReciclaApp.Offline;

// El usuario debe provenir de una sesión autenticada, nunca de texto ingresado libremente.
public sealed class OfflineStoreFactory(GiraApiSettings settings)
{
    public OfflineStore ForUser(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Usuario requerido.", nameof(userId));

        var scope = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            settings.EnvironmentName + "|" + settings.BaseAddress.AbsoluteUri + "|" + userId.ToString("D"))));
        var directory = Path.Combine(FileSystem.AppDataDirectory, "gira-offline", scope);
        Directory.CreateDirectory(directory);
        return new OfflineStore(Path.Combine(directory, "gira.db3"));
    }
}
