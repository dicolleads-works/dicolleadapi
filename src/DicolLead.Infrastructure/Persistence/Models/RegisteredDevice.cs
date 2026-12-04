using System;
using System.Collections.Generic;

namespace DicolLead.Infrastructure.Persistence.Models;

public partial class RegisteredDevice
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Platform { get; set; } = null!;

    public string? Browser { get; set; }

    public string DeviceKeyHash { get; set; } = null!;

    public DateTime RegisteredAtUtc { get; set; }

    public DateTime? LastUsedAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public virtual ICollection<RefreshSession> RefreshSessions { get; set; } = new List<RefreshSession>();

    public virtual User User { get; set; } = null!;
}
