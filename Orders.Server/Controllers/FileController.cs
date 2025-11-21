using Microsoft.AspNetCore.Mvc;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Controllers;

[ApiController]
[Route("file")]
public class FileController(IFileService fileService) : Controller
{
    [HttpGet("{fileId:guid}")]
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
    public async Task<IActionResult> Download(Guid fileId, CancellationToken token)
    {
        var file = await fileService.OpenReadStreamAsync(fileId, token);

        if (!file.HasValue)
        {
            return NotFound();
        }

        return File(
            file.Value.Stream,
            "application/octet-stream",
            file.Value.FileName,
            enableRangeProcessing: true);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Add(CancellationToken token)
    {
        if (Request.Form.Files.Count != 1)
        {
            return BadRequest();
        }

        IFormFile formFile = Request.Form.Files[0];
        using Stream fileStream = formFile.OpenReadStream();
        var request = new CreateFileRequest(formFile.FileName, fileStream);

        Guid fileId = await fileService.CreateDetachedFileAsync(request, token);

        return CreatedAtAction(nameof(Get), new { fileId }, new { Id = fileId });
    }
}
