using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DocumentProcessor.Models;

public class ProcessedDocument
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = default!;

    [MaxLength(100)]
    public string DocumentType { get; set; } = default!;

    public string Summary { get; set; } = default!;

    [Column(TypeName = "jsonb")]
    public string ExtractedEntities { get; set; } = "{}";

    public DateTimeOffset UploadedAt { get; set; }
    public DateTimeOffset ProcessedAt { get; set; } = DateTimeOffset.UtcNow;
}
