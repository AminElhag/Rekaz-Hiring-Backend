using BlobStorage.Core.DTOs;
using BlobStorage.Core.Exceptions;
using BlobStorage.Core.Interfaces;
using BlobStorage.Core.Models;

namespace BlobStorage.Core.Services;

public class BlobService : IBlobService
{
    private readonly IStorageBackend _storageBackend;
    private readonly IBlobMetadataRepository _metadataRepository;

    public BlobService(IStorageBackend storageBackend, IBlobMetadataRepository metadataRepository)
    {
        _storageBackend = storageBackend;
        _metadataRepository = metadataRepository;
    }

    public async Task StoreBlobAsync(StoreBlobRequest request, CancellationToken cancellationToken = default)
    {
        if (await _metadataRepository.ExistsAsync(request.Id, cancellationToken))
        {
            throw new BlobAlreadyExistsException(request.Id);
        }

        byte[] binaryData;
        try
        {
            binaryData = Convert.FromBase64String(request.Data);
        }
        catch (FormatException ex)
        {
            throw new InvalidBlobDataException("Invalid base64 data provided", ex);
        }

        await _storageBackend.StoreAsync(request.Id, binaryData, cancellationToken);

        var metadata = new BlobMetadata
        {
            Id = request.Id,
            Size = binaryData.Length,
            CreatedAt = DateTime.UtcNow,
            StorageBackend = _storageBackend.GetType().Name
        };

        await _metadataRepository.AddAsync(metadata, cancellationToken);
    }

    public async Task<BlobResponse> GetBlobAsync(string id, CancellationToken cancellationToken = default)
    {
        var metadata = await _metadataRepository.GetByIdAsync(id, cancellationToken);
        if (metadata == null)
        {
            throw new BlobNotFoundException(id);
        }

        var binaryData = await _storageBackend.RetrieveAsync(id, cancellationToken);

        return new BlobResponse
        {
            Id = metadata.Id,
            Data = Convert.ToBase64String(binaryData),
            Size = metadata.Size.ToString(),
            CreatedAt = metadata.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
        };
    }
}
