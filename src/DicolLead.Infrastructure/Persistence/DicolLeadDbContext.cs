using System;
using System.Collections.Generic;
using DicolLead.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace DicolLead.Infrastructure.Persistence;

public partial class DicolLeadDbContext : DbContext
{
    public DicolLeadDbContext(DbContextOptions<DicolLeadDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<OneTimeToken> OneTimeTokens { get; set; }

    public virtual DbSet<OtpChallenge> OtpChallenges { get; set; }

    public virtual DbSet<RefreshSession> RefreshSessions { get; set; }

    public virtual DbSet<RegisteredDevice> RegisteredDevices { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.CorrelationId).HasMaxLength(100);
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_Audit_CreatedAt");
            entity.Property(e => e.EntityId).HasMaxLength(100);
            entity.Property(e => e.EntityType).HasMaxLength(100);
            entity.Property(e => e.EventType).HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(64);
            entity.Property(e => e.UserAgent).HasMaxLength(500);

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Audit_Users");
        });

        modelBuilder.Entity<OneTimeToken>(entity =>
        {
            entity.HasIndex(e => e.TokenHash, "UX_OneTimeTokens_TokenHash").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_OneTime_CreatedAt");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Purpose).HasMaxLength(30);
            entity.Property(e => e.TokenHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.User).WithMany(p => p.OneTimeTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_OneTime_Users");
        });

        modelBuilder.Entity<OtpChallenge>(entity =>
        {
            entity.HasIndex(e => new { e.PhoneNumber, e.Purpose, e.CreatedAtUtc }, "IX_OtpChallenges_PhonePurpose").IsDescending(false, false, true);

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_OtpChallenges_CreatedAt");
            entity.Property(e => e.OtpHash).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Purpose).HasMaxLength(30);
        });

        modelBuilder.Entity<RefreshSession>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.DeviceId }, "IX_RefreshSessions_UserDevice");

            entity.HasIndex(e => e.TokenHash, "UX_RefreshSessions_TokenHash").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_Refresh_CreatedAt");
            entity.Property(e => e.TokenHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.Device).WithMany(p => p.RefreshSessions)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Refresh_Devices");

            entity.HasOne(d => d.User).WithMany(p => p.RefreshSessions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Refresh_Users");
        });

        modelBuilder.Entity<RegisteredDevice>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Devices_UserId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Browser).HasMaxLength(100);
            entity.Property(e => e.DeviceKeyHash).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Platform).HasMaxLength(100);
            entity.Property(e => e.RegisteredAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_Devices_RegisteredAt");

            entity.HasOne(d => d.User).WithMany(p => p.RegisteredDevices)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devices_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.NormalizedPhoneNumber, "UX_Users_NormalizedPhoneNumber").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_Users_CreatedAt");
            entity.Property(e => e.DisplayName).HasMaxLength(120);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Users_IsActive");
            entity.Property(e => e.NormalizedPhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PinHash).HasMaxLength(500);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())", "DF_Users_UpdatedAt");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
