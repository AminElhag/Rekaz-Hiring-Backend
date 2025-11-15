namespace BlobStorage.Core.Models;

public class BlobMetadata
{

    public string Id { get; set; } = string.Empty;
    
    public long Size { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public string StorageBackend { get; set; } = string.Empty;
}
