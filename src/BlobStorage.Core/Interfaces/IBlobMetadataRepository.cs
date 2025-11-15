using BlobStorage.Core.Models;

namespace BlobStorage.Core.Interfaces;

public interface IBlobMetadataRepository
{
   
    Task AddAsync(BlobMetadata metadata, CancellationToken cancellationToken = default);
    
    Task<BlobMetadata?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default);
    
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
