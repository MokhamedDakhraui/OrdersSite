using Orders.Server.Application.Cqrs.Queries;

namespace Orders.Server.Application.Features.Files.Queries.GetFileMetadata;

public record GetFileMetadataQuery(Guid FileId) : IQuery<OrderFileMetadata?>;
