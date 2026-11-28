using System.Security.Cryptography;

namespace ReciclaApi.Infrastructure.Storage;

public sealed record StoredFile(
    string NombreArchivo,
    string RutaLocal,
    string UrlPublica,
    string HashSha256,
    long TamanoBytes);

public interface IFileStorageService
{
    Task<StoredFile> SaveAsync(
        Stream content,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default);
}

public sealed record EvidenceStoragePaths(string RootPath)
{
    public string UploadsPath => Path.Combine(RootPath, "uploads");

    public static EvidenceStoragePaths FromConfiguration(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var root = configuration["Storage:RootPath"];
        if (string.IsNullOrWhiteSpace(root))
        {
            if (!environment.IsDevelopment())
                throw new InvalidOperationException("Configure Storage__RootPath con una ruta absoluta de almacenamiento de evidencias.");

            root = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        }

        if (!Path.IsPathFullyQualified(root))
            throw new InvalidOperationException("Storage:RootPath debe ser una ruta absoluta.");

        return new EvidenceStoragePaths(Path.GetFullPath(root));
    }
}

public sealed class LocalFileStorageService(EvidenceStoragePaths paths) : IFileStorageService
{
    public async Task<StoredFile> SaveAsync(
        Stream content,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var safeFileName = Path.GetFileName(fileName);
        var storedName = $"{Guid.NewGuid():N}_{safeFileName}";
        var normalizedFolder = folder.Replace('\\', '/').Trim('/');
        if (!normalizedFolder.StartsWith("uploads/", StringComparison.Ordinal) ||
            normalizedFolder.Split('/').Any(segment => segment is "." or ".." || string.IsNullOrWhiteSpace(segment)))
            throw new ArgumentException("Carpeta de evidencias inválida.", nameof(folder));

        var directory = Path.Combine(paths.RootPath, normalizedFolder.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(directory);

        var fullPath = Path.Combine(directory, storedName);
        await using (var fileStream = File.Create(fullPath))
            await content.CopyToAsync(fileStream, cancellationToken);

        var bytes = await File.ReadAllBytesAsync(fullPath, cancellationToken);
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

        return new StoredFile(
            storedName,
            fullPath,
            $"/{normalizedFolder}/{storedName}",
            hash,
            bytes.LongLength);
    }
}
