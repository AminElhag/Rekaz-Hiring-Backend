namespace BlobStorage.Core.Interfaces;


public interface IStorageBackend
{
    Task StoreAsync(string id, byte[] data, CancellationToken cancellationToken = default);
    
    Task<byte[]> RetrieveAsync(string id, CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default);
    
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
