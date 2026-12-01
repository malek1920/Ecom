using Ecom.Core.Services;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Ecom.infrastructure.Repositries.Service;

public class ImageManagementService(string webRootPath) : IImageManagementService
{
    private const string UploadPrefix = "/Images/uploads/";
    private readonly string uploadDirectory = Path.Combine(webRootPath, "Images", "uploads");

    public async Task<List<string>> AddImageAsync(IFormFileCollection files, string src)
    {
        if (files == null || files.Count is < 1 or > 8)
            throw new ValidationException("Sélectionnez entre une et huit photos.");

        var saved = new List<string>();
        Directory.CreateDirectory(uploadDirectory);
        try
        {
            foreach (var file in files)
            {
                if (file.Length is < 8 or > 5 * 1024 * 1024)
                    throw new ValidationException("Chaque photo doit peser au maximum 5 Mo.");
                using var input = file.OpenReadStream();
                byte[] header = new byte[8];
                await input.ReadExactlyAsync(header);
                var extension = header.SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}) ? ".png"
                    : header[0] == 255 && header[1] == 216 && header[2] == 255 ? ".jpg" : null;
                if (extension == null)
                    throw new ValidationException("Formats de photo acceptés : JPEG et PNG.");

                var name = Guid.NewGuid().ToString("N") + extension;
                await using var output = new FileStream(Path.Combine(uploadDirectory, name), FileMode.CreateNew);
                saved.Add(UploadPrefix + name);
                await output.WriteAsync(header);
                await input.CopyToAsync(output);
            }
            return saved;
        }
        catch
        {
            foreach (var url in saved) DeleteImageAsync(url);
            throw;
        }
    }

    public void DeleteImageAsync(string src)
    {
        // Les photos livrées avec le catalogue restent disponibles pour les nouvelles bases.
        if (src == null || !src.StartsWith(UploadPrefix, StringComparison.Ordinal)) return;
        var name = src[UploadPrefix.Length..];
        if (Path.GetFileName(name) != name || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _)) return;
        File.Delete(Path.Combine(uploadDirectory, name));
    }
}
