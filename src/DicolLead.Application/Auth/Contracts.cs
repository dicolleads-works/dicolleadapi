namespace DicolLead.Application.Auth;

public sealed record OtpRequest(string PhoneNumber);
public sealed record OtpVerifyRequest(Guid ChallengeId, string Otp);
public sealed record DeviceRequest(string Name, string Platform, string Browser);
public sealed record CreatePinRequest(string RegistrationToken, string Pin, DeviceRequest Device);
public sealed record LoginRequest(string PhoneNumber, string Pin, DeviceRequest Device);
public sealed record CompleteResetRequest(string ResetToken, string Pin);
public sealed record OtpChallengeResponse(Guid ChallengeId, DateTime ExpiresAt, DateTime ResendAvailableAt, string MaskedPhoneNumber, int AttemptsRemaining);
public sealed record TokenResponse(string? RegistrationToken = null, string? ResetToken = null);
public sealed record UserResponse(Guid Id, string PhoneNumber, string? DisplayName);
public sealed record AuthSessionResponse(UserResponse User, string AccessToken, DateTime AccessTokenExpiresAt, Guid DeviceId, string RefreshToken);
public sealed record DeviceResponse(Guid Id, string Name, string Platform, string? Browser, DateTime RegisteredAt, DateTime? LastUsedAt, bool Current);
