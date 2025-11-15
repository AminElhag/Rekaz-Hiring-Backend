namespace BlobStorage.Core.Exceptions;

public class BlobAlreadyExistsException : Exception
{
    public BlobAlreadyExistsException(string id)
        : base($"Blob with id '{id}' already exists")
    {
    }
}
