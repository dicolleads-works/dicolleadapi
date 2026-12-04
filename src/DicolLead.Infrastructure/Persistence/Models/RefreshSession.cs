using System;
using System.Collections.Generic;

namespace DicolLead.Infrastructure.Persistence.Models;

public partial class RefreshSession
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid DeviceId { get; set; }

    public string TokenHash { get; set; } = null!;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? LastUsedAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public Guid? ReplacedBySessionId { get; set; }

    public virtual RegisteredDevice Device { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
