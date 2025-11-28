using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Orders.Server.Controllers.Dto;

public class PagedListRequest
{
    [FromQuery]
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [FromQuery]
    [Range(1, int.MaxValue)]
    public int PageSize { get; init; } = 20;
}