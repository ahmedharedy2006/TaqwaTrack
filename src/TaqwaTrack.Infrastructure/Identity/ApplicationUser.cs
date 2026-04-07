using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TaqwaTrack.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser
{
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
}
