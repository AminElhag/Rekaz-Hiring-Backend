namespace BlobStorage.Core.Exceptions;

public class InvalidBlobDataException : Exception
{
    public InvalidBlobDataException(string message)
        : base(message)
    {
    }

    public InvalidBlobDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
