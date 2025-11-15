using BlobStorage.Core.Models;
using BlobStorage.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlobStorage.Infrastructure.Data;

public class BlobStorageDbContext : DbContext
{
    public BlobStorageDbContext(DbContextOptions<BlobStorageDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<BlobMetadata> BlobMetadata { get; set; } = null!;
    
    public DbSet<BlobDataEntity> BlobData { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure BlobMetadata
        modelBuilder.Entity<BlobMetadata>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Size).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.StorageBackend).IsRequired().HasMaxLength(100);
        });

        // Configure BlobDataEntity
        modelBuilder.Entity<BlobDataEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Data).IsRequired();
        });
    }
}
