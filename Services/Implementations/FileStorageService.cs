using SellerProductAPI.Common.Exceptions;
using SellerProductAPI.Services.Interfaces;

namespace SellerProductAPI.Services.Implementations;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public FileStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveImageAsync(IFormFile file, string subFolder)
    {
        if (file is null || file.Length == 0)
            throw new BadRequestException("Image file is required.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new BadRequestException($"Unsupported image type '{extension}'. Allowed types: {string.Join(", ", AllowedExtensions)}.");

        if (file.Length > MaxFileSizeBytes)
            throw new BadRequestException("Image size must not exceed 5 MB.");

        var webRoot = string.IsNullOrEmpty(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var uploadsFolder = Path.Combine(webRoot, "uploads", subFolder);
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{subFolder}/{fileName}";
    }
}
