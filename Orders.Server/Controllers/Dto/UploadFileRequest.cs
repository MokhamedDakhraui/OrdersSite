using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Orders.Server.Controllers.Dto;

public class UploadFileRequest
{
    [FromForm(Name = "file")]
    [Required(ErrorMessage = "Missing a file to upload.")]
    [MaxLength(1, ErrorMessage = "Uploading multiple files is not supported.")]
    public required List<IFormFile> Files { get; init; }
}