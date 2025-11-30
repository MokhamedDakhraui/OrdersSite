using Orders.Server.Application.Cqrs.Queries;

namespace Orders.Server.Application.Features.Files.Queries.DownloadFile;

public record DownloadFileQuery(Guid FileId) : IQuery<DownloadFileResult?>;
