using System.ComponentModel.DataAnnotations;

namespace NewBorn.Application.DTOs.Users;

public sealed class UserUpsertRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 3)]
    [RegularExpression("^[A-Za-z0-9._-]{3,20}$")]
    public string Username { get; set; } = string.Empty;

    [StringLength(200, MinimumLength = 6)]
    public string? Password { get; set; }

    [StringLength(200, MinimumLength = 6)]
    public string? ConfirmPassword { get; set; }

    public bool IsActive { get; set; } = true;

    [StringLength(4_000_000)]
    public string? ProfileImage { get; set; }
}
