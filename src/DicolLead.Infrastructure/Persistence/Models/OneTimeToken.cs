using System;
using System.Collections.Generic;

namespace DicolLead.Infrastructure.Persistence.Models;

public partial class OneTimeToken
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string Purpose { get; set; } = null!;

    public string TokenHash { get; set; } = null!;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? ConsumedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual User? User { get; set; }
}
