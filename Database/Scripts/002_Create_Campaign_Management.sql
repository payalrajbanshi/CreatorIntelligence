
USE CreatorIntelligence;
GO

IF OBJECT_ID('dbo.Campaigns', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Campaigns
    (
        Id UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_Campaigns_Id DEFAULT NEWSEQUENTIALID(),

        CampaignName NVARCHAR(200) NOT NULL,

        BrandName NVARCHAR(200) NOT NULL,

        ProductName NVARCHAR(200) NOT NULL,

        Description NVARCHAR(MAX) NULL,

        CampaignObjective NVARCHAR(1000) NULL,

        TargetAudience NVARCHAR(500) NULL,

        Status NVARCHAR(30) NOT NULL
            CONSTRAINT DF_Campaigns_Status DEFAULT 'Draft',

        StartDate DATE NULL,

        EndDate DATE NULL,

        CreatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_Campaigns_CreatedAt DEFAULT SYSUTCDATETIME(),

        UpdatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_Campaigns_UpdatedAt DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_Campaigns PRIMARY KEY (Id),

        CONSTRAINT CK_Campaigns_Status
            CHECK (Status IN ('Draft', 'Active', 'Paused', 'Completed', 'Archived')),

        CONSTRAINT CK_Campaigns_DateRange
            CHECK (EndDate IS NULL OR StartDate IS NULL OR EndDate >= StartDate)
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Campaigns_Status'
      AND object_id = OBJECT_ID('dbo.Campaigns')
)
BEGIN
    CREATE INDEX IX_Campaigns_Status
        ON dbo.Campaigns(Status);
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Campaigns_CreatedAt'
      AND object_id = OBJECT_ID('dbo.Campaigns')
)
BEGIN
    CREATE INDEX IX_Campaigns_CreatedAt
        ON dbo.Campaigns(CreatedAt DESC);
END;
GO
