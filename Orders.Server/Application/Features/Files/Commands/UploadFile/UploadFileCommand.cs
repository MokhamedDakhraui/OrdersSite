using Orders.Server.Application.Cqrs.Commands;

namespace Orders.Server.Application.Features.Files.Commands.UploadFile;

public record UploadFileCommand(string FileName, string ContentType, Stream Stream) : ICommand<Guid>;
