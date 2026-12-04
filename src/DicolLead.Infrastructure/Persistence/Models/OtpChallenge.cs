using System;
using System.Collections.Generic;

namespace DicolLead.Infrastructure.Persistence.Models;

public partial class OtpChallenge
{
    public Guid Id { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string Purpose { get; set; } = null!;

    public string OtpHash { get; set; } = null!;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime ResendAvailableAtUtc { get; set; }

    public int AttemptsRemaining { get; set; }

    public int ResendCount { get; set; }

    public DateTime? ConsumedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
