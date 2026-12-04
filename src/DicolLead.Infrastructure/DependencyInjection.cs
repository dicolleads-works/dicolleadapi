using DicolLead.Application.Abstractions.Auth;
using DicolLead.Application.Abstractions.Persistence;
using DicolLead.Infrastructure.Auth;
using DicolLead.Infrastructure.Persistence;
using DicolLead.Infrastructure.Persistence.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace DicolLead.Infrastructure;

public static class DependencyInjection { public static IServiceCollection AddInfrastructure(this IServiceCollection s, IConfiguration c) { s.Configure<AuthOptions>(c.GetSection(AuthOptions.Section)); s.AddDbContext<DicolLeadDbContext>(o => o.UseSqlServer(c.GetConnectionString("DicolLead"))); s.AddScoped<IUnitOfWork, UnitOfWork>(); s.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>(); s.AddScoped<TokenFactory>(); s.AddScoped<IOtpSender, DevelopmentOtpSender>(); s.AddScoped<IAuthService, AuthService>(); return s; } }
