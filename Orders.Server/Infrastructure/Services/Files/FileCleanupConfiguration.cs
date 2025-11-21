using System.ComponentModel.DataAnnotations;

namespace Orders.Server.Infrastructure.Services.Files;

public record FileCleanupConfiguration
{
    [Required]
    public TimeSpan ExpirationTime { get; set; }

    [Required]
    public TimeSpan CheckInterval { get; set; }
}
