using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace DicolLead.Infrastructure.Auth;

public sealed class TokenFactory(IOptions<AuthOptions> options) { private readonly AuthOptions o = options.Value; public (string Token, DateTime ExpiresAt) Access(Guid userId, Guid deviceId, string phone) { var expiry = DateTime.UtcNow.AddMinutes(o.AccessTokenMinutes); var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(o.SigningKey)), SecurityAlgorithms.HmacSha256); var jwt = new JwtSecurityToken(o.Issuer, o.Audience, [new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()), new Claim("device_id", deviceId.ToString()), new Claim("phone", phone)], expires: expiry, signingCredentials: creds); return (new JwtSecurityTokenHandler().WriteToken(jwt), expiry); } public static string RandomToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)); public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))); public static string Otp() => RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6"); }
