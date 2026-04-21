using System.ComponentModel.DataAnnotations;

namespace HueResolve.Api.Contracts.Admin;

public sealed class AdminLoginRequest
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;
}

public sealed record AdminLoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AdminUserDto User);

public sealed record AdminUserDto(
    Guid Id,
    string FullName,
    string Username,
    string Role);
