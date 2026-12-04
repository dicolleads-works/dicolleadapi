IF DB_ID(N'DicolLead') IS NULL CREATE DATABASE DicolLead;
GO
USE DicolLead;
GO
CREATE TABLE dbo.Users(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_Users PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
 PhoneNumber nvarchar(20) NOT NULL,
 NormalizedPhoneNumber nvarchar(20) NOT NULL,
 PinHash nvarchar(500) NULL,
 DisplayName nvarchar(120) NULL,
 IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
 FailedPinAttempts int NOT NULL CONSTRAINT DF_Users_FailedPinAttempts DEFAULT 0,
 LockedUntilUtc datetime2 NULL,
 CreatedAtUtc datetime2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAtUtc datetime2 NOT NULL CONSTRAINT DF_Users_UpdatedAt DEFAULT SYSUTCDATETIME(),
 RowVersion rowversion NOT NULL
);
CREATE UNIQUE INDEX UX_Users_NormalizedPhoneNumber ON dbo.Users(NormalizedPhoneNumber);

CREATE TABLE dbo.OtpChallenges(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_OtpChallenges PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
 PhoneNumber nvarchar(20) NOT NULL,
 Purpose nvarchar(30) NOT NULL,
 OtpHash nvarchar(500) NOT NULL,
 ExpiresAtUtc datetime2 NOT NULL,
 ResendAvailableAtUtc datetime2 NOT NULL,
 AttemptsRemaining int NOT NULL,
 ResendCount int NOT NULL CONSTRAINT DF_OtpChallenges_ResendCount DEFAULT 0,
 ConsumedAtUtc datetime2 NULL,
 CreatedAtUtc datetime2 NOT NULL CONSTRAINT DF_OtpChallenges_CreatedAt DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_OtpChallenges_PhonePurpose ON dbo.OtpChallenges(PhoneNumber,Purpose,CreatedAtUtc DESC);

CREATE TABLE dbo.RegisteredDevices(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_RegisteredDevices PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
 UserId uniqueidentifier NOT NULL,
 Name nvarchar(150) NOT NULL,
 Platform nvarchar(100) NOT NULL,
 Browser nvarchar(100) NULL,
 DeviceKeyHash nvarchar(500) NOT NULL,
 RegisteredAtUtc datetime2 NOT NULL CONSTRAINT DF_Devices_RegisteredAt DEFAULT SYSUTCDATETIME(),
 LastUsedAtUtc datetime2 NULL,
 RevokedAtUtc datetime2 NULL,
 CONSTRAINT FK_Devices_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(Id)
);
CREATE INDEX IX_Devices_UserId ON dbo.RegisteredDevices(UserId);

CREATE TABLE dbo.RefreshSessions(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_RefreshSessions PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
 UserId uniqueidentifier NOT NULL,
 DeviceId uniqueidentifier NOT NULL,
 TokenHash char(64) NOT NULL,
 ExpiresAtUtc datetime2 NOT NULL,
 CreatedAtUtc datetime2 NOT NULL CONSTRAINT DF_Refresh_CreatedAt DEFAULT SYSUTCDATETIME(),
 LastUsedAtUtc datetime2 NULL,
 RevokedAtUtc datetime2 NULL,
 ReplacedBySessionId uniqueidentifier NULL,
 CONSTRAINT FK_Refresh_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(Id),
 CONSTRAINT FK_Refresh_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.RegisteredDevices(Id)
);
CREATE UNIQUE INDEX UX_RefreshSessions_TokenHash ON dbo.RefreshSessions(TokenHash);
CREATE INDEX IX_RefreshSessions_UserDevice ON dbo.RefreshSessions(UserId,DeviceId);

CREATE TABLE dbo.OneTimeTokens(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_OneTimeTokens PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
 UserId uniqueidentifier NULL,
 PhoneNumber nvarchar(20) NOT NULL,
 Purpose nvarchar(30) NOT NULL,
 TokenHash char(64) NOT NULL,
 ExpiresAtUtc datetime2 NOT NULL,
 ConsumedAtUtc datetime2 NULL,
 CreatedAtUtc datetime2 NOT NULL CONSTRAINT DF_OneTime_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_OneTime_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(Id)
);
CREATE UNIQUE INDEX UX_OneTimeTokens_TokenHash ON dbo.OneTimeTokens(TokenHash);

CREATE TABLE dbo.AuditLogs(
 Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLogs PRIMARY KEY,
 UserId uniqueidentifier NULL,
 EventType nvarchar(100) NOT NULL,
 EntityType nvarchar(100) NULL,
 EntityId nvarchar(100) NULL,
 IpAddress nvarchar(64) NULL,
 UserAgent nvarchar(500) NULL,
 CorrelationId nvarchar(100) NULL,
 CreatedAtUtc datetime2 NOT NULL CONSTRAINT DF_Audit_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Audit_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(Id)
);
GO
