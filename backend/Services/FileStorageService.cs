using backend.Data;
using backend.Models;

namespace backend.Services;

public class FileStorageService(AppDBContext context)
{
    public async Task<string> StageAsync(IFormFile file, long userId, string extension, bool isPublic, long? clubId = null)
    {
        var mime = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".txt" => "text/plain",
            _ => throw new ArgumentException("Unsupported file type")
        };
        if (file.Length <= 0 || file.Length > 10 * 1024 * 1024 || (isPublic && !mime.StartsWith("image/")))
            throw new ArgumentException("Invalid file");
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer);
        var name = Path.GetFileNameWithoutExtension(file.FileName.Replace('\\', '/'));
        name = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').Take(100).ToArray());
        if (name.Length == 0) name = "attachment";
        var entry = new UploadedFile
        {
            UserId = userId,
            ClubId = clubId,
            IsPublic = isPublic,
            FileName = name + extension,
            ContentType = mime,
            FileSize = buffer.Length,
            FileData = buffer.ToArray()
        };
        context.UploadedFiles.Add(entry);
        return $"/api/files/{entry.Id:D}/{entry.FileName}";
    }
}
