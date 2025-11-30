using Microsoft.AspNetCore.Mvc;
using Orders.Server.Application.Cqrs.Dispatcher;
using Orders.Server.Application.Features.Files.Commands.UploadFile;
using Orders.Server.Application.Features.Files.Queries.DownloadFile;
using Orders.Server.Application.Features.Files.Queries.GetFileMetadata;
using Orders.Server.Controllers.Dto;

namespace Orders.Server.Controllers;

[ApiController]
[Route("file")]
public class FileController(IDispatcher dispatcher) : Controller
{
    [HttpGet("{fileId:guid}")]
    [ResponseCache(Duration = 30 * 60 * 60, Location = ResponseCacheLocation.Any)]
    public async Task<ActionResult<OrderFileMetadata>> Get(Guid fileId, CancellationToken token)
    {
        var query = new GetFileMetadataQuery(fileId);
        var fileMetadata = await dispatcher.QueryAsync(query, token);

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
        var query = new DownloadFileQuery(fileId);
        var file = await dispatcher.QueryAsync(query, token);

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

        var uploadFileCommand = new UploadFileCommand(file.FileName, file.ContentType, fileStream);

        Guid fileId = await dispatcher.SendAsync(uploadFileCommand, token);

        return CreatedAtAction(nameof(Get), new { fileId }, new { Id = fileId });
    }
}
