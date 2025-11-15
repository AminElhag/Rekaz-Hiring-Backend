using BlobStorage.Core.DTOs;

namespace BlobStorage.Core.Interfaces;

public interface IBlobService
{

    Task StoreBlobAsync(StoreBlobRequest request, CancellationToken cancellationToken = default);
    
    Task<BlobResponse> GetBlobAsync(string id, CancellationToken cancellationToken = default);
}
