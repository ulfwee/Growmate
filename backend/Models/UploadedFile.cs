using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("uploaded_files")]
public class UploadedFile
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("user_id")]
    public long? UserId { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("file_name")]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("content_type")]
    public string ContentType { get; set; } = string.Empty;

    [Column("file_size")]
    public long FileSize { get; set; }

    [Required]
    [Column("file_data", TypeName = "bytea")]
    public byte[] FileData { get; set; } = Array.Empty<byte>();

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("club_id")]
    public long? ClubId { get; set; }

    [Column("is_public")]
    public bool IsPublic { get; set; }

    public User? User { get; set; }
}