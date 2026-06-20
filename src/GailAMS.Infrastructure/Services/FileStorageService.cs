using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace GailAMS.Infrastructure.Services;

public class FileStorageService(IConfiguration config)
{
    private string BasePath => config["FileStorage:BasePath"] ?? "uploads";

    public async Task<string?> SaveAsync(IFormFile? file, string folder)
    {
        if (file == null || file.Length == 0) return null;
        var dir = Path.Combine(BasePath, folder);
        Directory.CreateDirectory(dir);
        var ext      = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var path     = Path.Combine(dir, fileName);
        await using var stream = File.Create(path);
        await file.CopyToAsync(stream);
        return Path.Combine(folder, fileName).Replace("\\", "/");
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return;
        var full = Path.Combine(BasePath, relativePath);
        if (File.Exists(full)) File.Delete(full);
    }
}
