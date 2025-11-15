namespace BlobStorage.Core.Exceptions;

public class BlobNotFoundException : Exception
{
    public BlobNotFoundException(string id)
        : base($"Blob with id '{id}' not found")
    {
    }

    public BlobNotFoundException(string id, Exception innerException)
        : base($"Blob with id '{id}' not found", innerException)
    {
    }
}
