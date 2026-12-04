using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DicolLead.Application.Abstractions.Auth;
using DicolLead.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DicolLead.Api.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(IAuthService auth, IConfiguration config) : ControllerBase
{
    [HttpPost("otp/request")][AllowAnonymous] public async Task<ActionResult<OtpChallengeResponse>> RequestOtp(OtpRequest r, CancellationToken ct) => Ok(await auth.RequestOtpAsync(r, Ip(), ct));
    [HttpPost("otp/verify")][AllowAnonymous] public async Task<ActionResult<TokenResponse>> Verify(OtpVerifyRequest r, CancellationToken ct) => Ok(await auth.VerifyOtpAsync(r, ct));
    [HttpPost("otp/resend")][AllowAnonymous] public async Task<ActionResult<OtpChallengeResponse>> Resend([FromBody] ResendRequest r, CancellationToken ct) => Ok(await auth.ResendOtpAsync(r.ChallengeId, Ip(), ct));
    [HttpPost("pin")][AllowAnonymous] public async Task<IActionResult> CreatePin(CreatePinRequest r, CancellationToken ct) { await auth.CreatePinAsync(r, ct); return NoContent(); }
    [HttpPost("login")][AllowAnonymous] public async Task<ActionResult<AuthSessionResponse>> Login(LoginRequest r, CancellationToken ct) { var x = await auth.LoginAsync(r, Ip(), Request.Headers.UserAgent.ToString(), ct); SetCookie(x.RefreshToken); return Ok(x with { RefreshToken = "" }); }
    [HttpPost("refresh")][AllowAnonymous] public async Task<ActionResult<AuthSessionResponse>> Refresh(CancellationToken ct) { if (!Request.Cookies.TryGetValue("dicol_refresh", out var token)) return Unauthorized(); var x = await auth.RefreshAsync(token, Ip(), Request.Headers.UserAgent.ToString(), ct); SetCookie(x.RefreshToken); return Ok(x with { RefreshToken = "" }); }
    [HttpPost("logout")][AllowAnonymous] public async Task<IActionResult> Logout(CancellationToken ct) { Request.Cookies.TryGetValue("dicol_refresh", out var token); await auth.LogoutAsync(token, ct); Response.Cookies.Delete("dicol_refresh", Cookie()); return NoContent(); }
    [HttpPost("pin/reset/request")][AllowAnonymous] public async Task<ActionResult<OtpChallengeResponse>> ResetRequest(OtpRequest r, CancellationToken ct) => Ok(await auth.RequestResetAsync(r, Ip(), ct));
    [HttpPost("pin/reset/resend")][AllowAnonymous] public async Task<ActionResult<OtpChallengeResponse>> ResetResend(ResendRequest r, CancellationToken ct) => Ok(await auth.ResendResetAsync(r.ChallengeId, Ip(), ct));
    [HttpPost("pin/reset/verify")][AllowAnonymous] public async Task<ActionResult<TokenResponse>> ResetVerify(OtpVerifyRequest r, CancellationToken ct) => Ok(await auth.VerifyResetAsync(r, ct));
    [HttpPost("pin/reset/complete")][AllowAnonymous] public async Task<IActionResult> ResetComplete(CompleteResetRequest r, CancellationToken ct) { await auth.CompleteResetAsync(r, ct); return NoContent(); }
    [HttpGet("devices")][Authorize] public async Task<ActionResult<IReadOnlyList<DeviceResponse>>> Devices(CancellationToken ct) => Ok(await auth.DevicesAsync(UserId(), DeviceId(), ct));
    [HttpDelete("devices/{id:guid}")][Authorize] public async Task<IActionResult> Remove(Guid id, CancellationToken ct) { if (id == DeviceId()) return BadRequest(new { message = "Current device cannot be removed." }); await auth.RemoveDeviceAsync(UserId(), id, ct); return NoContent(); }
    private Guid UserId() => Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!); private Guid? DeviceId() => Guid.TryParse(User.FindFirstValue("device_id"), out var x) ? x : null; private string Ip() => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    private void SetCookie(string token) => Response.Cookies.Append("dicol_refresh", token, Cookie()); private CookieOptions Cookie() => new() { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, Path = "/api/auth", Expires = DateTimeOffset.UtcNow.AddDays(config.GetValue<int>("Auth:RefreshTokenDays", 30)) };
}
public sealed record ResendRequest(Guid ChallengeId);
