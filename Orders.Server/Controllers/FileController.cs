using Microsoft.AspNetCore.Mvc;
using MimeDetective;
using MimeDetective.Engine;
using Orders.Server.Controllers.Dto;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Controllers;

[ApiController]
[Route("file")]
public class FileController(IFileService fileService) : Controller
{
    [HttpGet("{fileId:guid}")]
    [ResponseCache(Duration = 30 * 60 * 60, Location = ResponseCacheLocation.Any)]
    public async Task<ActionResult<OrderFileMetadata>> Get(Guid fileId, CancellationToken token)
    {
        var fileMetadata = await fileService.GetFileMetadataAsync(fileId, token);

        if (fileMetadata == null)
        {
            return NotFound();
        }

        return Json(fileMetadata);
    }

    [HttpGet("{fileId:guid}/download")]
    [ResponseCache(Duration = 30 * 60 * 60, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Download(Guid fileId, CancellationToken token)
    {
        var file = await fileService.OpenReadStreamAsync(fileId, token);

        if (file == null)
        {
            return NotFound();
        }

        return File(
            file.Stream,
            file.ContentType,
            file.FileName,
            enableRangeProcessing: true);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Upload(UploadFileRequest request, CancellationToken token)
    {
        IFormFile file = request.Files[0];
        using Stream fileStream = file.OpenReadStream();

        var createFileRequest = new CreateFileCommand(file.FileName, file.ContentType, fileStream);

        Guid fileId = await fileService.CreateDetachedFileAsync(createFileRequest, token);

        return CreatedAtAction(nameof(Get), new { fileId }, new { Id = fileId });
    }
}
