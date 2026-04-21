using Microsoft.EntityFrameworkCore;
using DocumentProcessor.Models;

namespace DocumentProcessor.Data;

public class DocumentDbContext : DbContext
{
    public DocumentDbContext(DbContextOptions<DocumentDbContext> options) : base(options)
    {
    }

    public DbSet<ProcessedDocument> ProcessedDocuments => Set<ProcessedDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Configuration for JSON column
        modelBuilder.Entity<ProcessedDocument>()
            .Property(j => j.ExtractedEntities)
            .HasColumnType("jsonb");
    }
}
