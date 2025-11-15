using BlobStorage.Core.DTOs;
using BlobStorage.Core.Exceptions;
using BlobStorage.Core.Interfaces;
using BlobStorage.Core.Models;
using BlobStorage.Core.Services;
using Moq;
using Xunit;

namespace BlobStorage.Tests.Services;

public class BlobServiceTests
{
    private readonly Mock<IStorageBackend> _mockStorageBackend;
    private readonly Mock<IBlobMetadataRepository> _mockMetadataRepository;
    private readonly BlobService _blobService;

    public BlobServiceTests()
    {
        _mockStorageBackend = new Mock<IStorageBackend>();
        _mockMetadataRepository = new Mock<IBlobMetadataRepository>();
        _blobService = new BlobService(_mockStorageBackend.Object, _mockMetadataRepository.Object);
    }

    [Fact]
    public async Task StoreBlobAsync_WithValidData_StoresSuccessfully()
    {
        var request = new StoreBlobRequest
        {
            Id = "test-id",
            Data = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("Hello World"))
        };

        _mockMetadataRepository.Setup(x => x.ExistsAsync(request.Id, default))
            .ReturnsAsync(false);

        _mockStorageBackend.Setup(x => x.StoreAsync(It.IsAny<string>(), It.IsAny<byte[]>(), default))
            .Returns(Task.CompletedTask);

        _mockMetadataRepository.Setup(x => x.AddAsync(It.IsAny<BlobMetadata>(), default))
            .Returns(Task.CompletedTask);

        // Act
        await _blobService.StoreBlobAsync(request);

        // Assert
        _mockStorageBackend.Verify(x => x.StoreAsync(request.Id, It.IsAny<byte[]>(), default), Times.Once);
        _mockMetadataRepository.Verify(x => x.AddAsync(It.IsAny<BlobMetadata>(), default), Times.Once);
    }

    [Fact]
    public async Task StoreBlobAsync_WithInvalidBase64_ThrowsInvalidBlobDataException()
    {
        var request = new StoreBlobRequest
        {
            Id = "test-id",
            Data = "not-valid-base64!!!"
        };

        _mockMetadataRepository.Setup(x => x.ExistsAsync(request.Id, default))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidBlobDataException>(() => _blobService.StoreBlobAsync(request));
    }

    [Fact]
    public async Task StoreBlobAsync_WithExistingId_ThrowsBlobAlreadyExistsException()
    {
        var request = new StoreBlobRequest
        {
            Id = "existing-id",
            Data = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("Hello World"))
        };

        _mockMetadataRepository.Setup(x => x.ExistsAsync(request.Id, default))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<BlobAlreadyExistsException>(() => _blobService.StoreBlobAsync(request));
    }

    [Fact]
    public async Task GetBlobAsync_WithExistingBlob_ReturnsCorrectData()
    {
        var id = "test-id";
        var originalData = System.Text.Encoding.UTF8.GetBytes("Hello World");
        var metadata = new BlobMetadata
        {
            Id = id,
            Size = originalData.Length,
            CreatedAt = DateTime.UtcNow,
            StorageBackend = "TestBackend"
        };

        _mockMetadataRepository.Setup(x => x.GetByIdAsync(id, default))
            .ReturnsAsync(metadata);

        _mockStorageBackend.Setup(x => x.RetrieveAsync(id, default))
            .ReturnsAsync(originalData);

        var result = await _blobService.GetBlobAsync(id);

        Assert.Equal(id, result.Id);
        Assert.Equal(Convert.ToBase64String(originalData), result.Data);
        Assert.Equal(originalData.Length.ToString(), result.Size);
    }

    [Fact]
    public async Task GetBlobAsync_WithNonExistingBlob_ThrowsBlobNotFoundException()
    {
        var id = "non-existing-id";

        _mockMetadataRepository.Setup(x => x.GetByIdAsync(id, default))
            .ReturnsAsync((BlobMetadata?)null);

        await Assert.ThrowsAsync<BlobNotFoundException>(() => _blobService.GetBlobAsync(id));
    }

    [Fact]
    public async Task StoreBlobAsync_StoresCorrectMetadata()
    {
        var request = new StoreBlobRequest
        {
            Id = "test-id",
            Data = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("Test Data"))
        };

        BlobMetadata? capturedMetadata = null;

        _mockMetadataRepository.Setup(x => x.ExistsAsync(request.Id, default))
            .ReturnsAsync(false);

        _mockMetadataRepository.Setup(x => x.AddAsync(It.IsAny<BlobMetadata>(), default))
            .Callback<BlobMetadata, CancellationToken>((m, ct) => capturedMetadata = m)
            .Returns(Task.CompletedTask);

        await _blobService.StoreBlobAsync(request);

        Assert.NotNull(capturedMetadata);
        Assert.Equal(request.Id, capturedMetadata!.Id);
        Assert.Equal(9, capturedMetadata.Size); // "Test Data" is 9 bytes
        Assert.True((DateTime.UtcNow - capturedMetadata.CreatedAt).TotalSeconds < 1);
    }
}
