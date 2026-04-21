using HueResolve.Api.Contracts.Admin;
using HueResolve.Api.Data;
using HueResolve.Api.Infrastructure.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using HueResolve.Api.Configuration;

namespace HueResolve.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/auth")]
public sealed class AuthController(
    HueResolveDbContext dbContext,
    PasswordHasher passwordHasher,
    TokenService tokenService,
    IOptions<JwtOptions> jwtOptions) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<AdminLoginResponse>> LoginAsync(
        [FromBody] AdminLoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Username == request.Username.Trim(), cancellationToken);

        if (user is null || !passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
        {
            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác." });
        }

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(jwtOptions.Value.ExpirationMinutes);
        var accessToken = tokenService.CreateToken(user);

        return Ok(
            new AdminLoginResponse(
                accessToken,
                expiresAtUtc,
                new AdminUserDto(user.Id, user.FullName, user.Username, user.Role?.Name ?? "Admin")));
    }
}
