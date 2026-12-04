using DicolLead.Application.Auth;
namespace DicolLead.Application.Abstractions.Auth;

public interface IAuthService
{
    Task<OtpChallengeResponse> RequestOtpAsync(OtpRequest request, string ip, CancellationToken ct);
    Task<OtpChallengeResponse> ResendOtpAsync(Guid challengeId, string ip, CancellationToken ct);
    Task<TokenResponse> VerifyOtpAsync(OtpVerifyRequest request, CancellationToken ct);
    Task CreatePinAsync(CreatePinRequest request, CancellationToken ct);
    Task<AuthSessionResponse> LoginAsync(LoginRequest request, string ip, string userAgent, CancellationToken ct);
    Task<AuthSessionResponse> RefreshAsync(string refreshToken, string ip, string userAgent, CancellationToken ct);
    Task LogoutAsync(string? refreshToken, CancellationToken ct);
    Task<OtpChallengeResponse> RequestResetAsync(OtpRequest request, string ip, CancellationToken ct);
    Task<OtpChallengeResponse> ResendResetAsync(Guid challengeId, string ip, CancellationToken ct);
    Task<TokenResponse> VerifyResetAsync(OtpVerifyRequest request, CancellationToken ct);
    Task CompleteResetAsync(CompleteResetRequest request, CancellationToken ct);
    Task<IReadOnlyList<DeviceResponse>> DevicesAsync(Guid userId, Guid? currentDeviceId, CancellationToken ct);
    Task RemoveDeviceAsync(Guid userId, Guid deviceId, CancellationToken ct);
}
