using BlobStorage.Core.DTOs;
using BlobStorage.Core.Exceptions;
using BlobStorage.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlobStorage.Api.Controllers;

[ApiController]
[Route("v1/blobs")]
[Produces("application/json")]
public class BlobsController : ControllerBase
{
    private readonly IBlobService _blobService;
    private readonly ILogger<BlobsController> _logger;

    public BlobsController(IBlobService blobService, ILogger<BlobsController> logger)
    {
        _blobService = blobService;
        _logger = logger;
    }
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> StoreBlob([FromBody] StoreBlobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _blobService.StoreBlobAsync(request, cancellationToken);

            _logger.LogInformation("Successfully stored blob with id: {BlobId}", request.Id);

            return CreatedAtAction(
                nameof(GetBlob),
                new { id = request.Id },
                new { message = "Blob stored successfully", id = request.Id });
        }
        catch (InvalidBlobDataException ex)
        {
            _logger.LogWarning(ex, "Invalid blob data for id: {BlobId}", request.Id);
            return BadRequest(new { error = ex.Message });
        }
        catch (BlobAlreadyExistsException ex)
        {
            _logger.LogWarning(ex, "Blob already exists with id: {BlobId}", request.Id);
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error storing blob with id: {BlobId}", request.Id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while storing the blob" });
        }
    }
    
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BlobResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBlob(string id, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _blobService.GetBlobAsync(id, cancellationToken);

            _logger.LogInformation("Successfully retrieved blob with id: {BlobId}", id);

            return Ok(response);
        }
        catch (BlobNotFoundException ex)
        {
            _logger.LogWarning(ex, "Blob not found with id: {BlobId}", id);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blob with id: {BlobId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while retrieving the blob" });
        }
    }
}
