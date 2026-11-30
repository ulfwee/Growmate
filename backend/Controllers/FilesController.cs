using System.Security.Claims;
using backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(AppDBContext context) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("{id:guid}/{name}")]
    public async Task<IActionResult> Get(Guid id, string name)
    {
        var metadata = await context.UploadedFiles.AsNoTracking().Where(f => f.Id == id)
            .Select(f => new { f.IsPublic, f.ClubId, f.UserId, f.FileName, f.ContentType }).SingleOrDefaultAsync();
        if (metadata == null || metadata.FileName != name) return NotFound();
        if (!metadata.IsPublic)
        {
            if (!long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            if (!metadata.ClubId.HasValue || !await context.ClubMembers.AnyAsync(m => m.ClubId == metadata.ClubId && m.UserId == userId && m.Status == "active")) return Forbid();
        }
        var data = await context.UploadedFiles.AsNoTracking().Where(f => f.Id == id).Select(f => f.FileData).SingleOrDefaultAsync();
        if (data == null) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Cache-Control"] = metadata.IsPublic ? "public, max-age=86400" : "private, no-store";
        return metadata.ContentType.StartsWith("image/") ? File(data, metadata.ContentType) : File(data, "application/octet-stream", metadata.FileName);
    }
}
