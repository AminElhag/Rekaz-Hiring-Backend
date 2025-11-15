using System.ComponentModel.DataAnnotations;

namespace BlobStorage.Core.DTOs;

public class StoreBlobRequest
{
   
    [Required(ErrorMessage = "Id is required")]
    public string Id { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Data is required")]
    public string Data { get; set; } = string.Empty;
}
