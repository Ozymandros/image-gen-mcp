namespace ImageGen.Infrastructure.Common;

/// <summary>
/// Shared utility for persisting image bytes to disk.
/// Lives in Infrastructure.Common so both adapters share exactly one copy (DRY).
/// </summary>
public static class ImageFileHelper
{
    /// <summary>
    /// Saves <paramref name="imageBytes"/> to <paramref name="outputDirectory"/> and returns the full path.
    /// The filename is derived from the timestamp and optional seed to guarantee uniqueness.
    /// </summary>
    public static async Task<string> SaveAsync(
        byte[] imageBytes,
        string outputDirectory,
        string providerId,
        int? seed,
        string format = "png",
        CancellationToken ct = default)
    {
        Directory.CreateDirectory(outputDirectory);

        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
        var seedPart  = seed.HasValue ? $"_s{seed}" : string.Empty;
        var fileName  = $"{providerId}_{timestamp}{seedPart}.{format}";
        var fullPath  = Path.Combine(outputDirectory, fileName);

        await File.WriteAllBytesAsync(fullPath, imageBytes, ct);
        return fullPath;
    }
}
