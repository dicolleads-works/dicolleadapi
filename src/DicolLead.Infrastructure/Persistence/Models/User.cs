using System;
using System.Collections.Generic;

namespace DicolLead.Infrastructure.Persistence.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string NormalizedPhoneNumber { get; set; } = null!;

    public string? PinHash { get; set; }

    public string? DisplayName { get; set; }

    public bool IsActive { get; set; }

    public int FailedPinAttempts { get; set; }

    public DateTime? LockedUntilUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<OneTimeToken> OneTimeTokens { get; set; } = new List<OneTimeToken>();

    public virtual ICollection<RefreshSession> RefreshSessions { get; set; } = new List<RefreshSession>();

    public virtual ICollection<RegisteredDevice> RegisteredDevices { get; set; } = new List<RegisteredDevice>();
}
