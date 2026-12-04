using System.Text;
using DicolLead.Api.Middleware;
using DicolLead.Infrastructure;
using DicolLead.Infrastructure.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args); builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen(); builder.Services.AddInfrastructure(builder.Configuration); var auth = builder.Configuration.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? throw new InvalidOperationException("Auth config missing"); builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => { o.TokenValidationParameters = new() { ValidateIssuer = true, ValidIssuer = auth.Issuer, ValidateAudience = true, ValidAudience = auth.Audience, ValidateLifetime = true, ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.SigningKey)), ClockSkew = TimeSpan.FromSeconds(30) }; }); builder.Services.AddAuthorization(); builder.Services.AddCors(o => o.AddPolicy("Angular", p => p.WithOrigins(builder.Configuration["Cors:AngularOrigin"]!).AllowAnyHeader().AllowAnyMethod().AllowCredentials())); builder.Services.AddRateLimiter(o => o.AddFixedWindowLimiter("auth", x => { x.PermitLimit = 20; x.Window = TimeSpan.FromMinutes(1); x.QueueLimit = 0; }));
var app = builder.Build(); app.UseMiddleware<ExceptionMiddleware>(); if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection(); app.UseCors("Angular"); app.UseRateLimiter(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireRateLimiting("auth"); app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous(); app.Run();
public partial class Program { }
