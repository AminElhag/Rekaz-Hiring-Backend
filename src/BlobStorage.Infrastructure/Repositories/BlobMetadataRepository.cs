using BlobStorage.Core.Interfaces;
using BlobStorage.Core.Models;
using BlobStorage.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlobStorage.Infrastructure.Repositories;

public class BlobMetadataRepository : IBlobMetadataRepository
{
    private readonly BlobStorageDbContext _context;

    public BlobMetadataRepository(BlobStorageDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(BlobMetadata metadata, CancellationToken cancellationToken = default)
    {
        await _context.BlobMetadata.AddAsync(metadata, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<BlobMetadata?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.BlobMetadata
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.BlobMetadata
            .AnyAsync(b => b.Id == id, cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var metadata = await _context.BlobMetadata
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (metadata != null)
        {
            _context.BlobMetadata.Remove(metadata);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
