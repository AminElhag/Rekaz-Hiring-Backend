namespace BlobStorage.Infrastructure.Data.Entities;

public class BlobDataEntity
{
    public string Id { get; set; } = string.Empty;
    
    public byte[] Data { get; set; } = Array.Empty<byte>();
}
