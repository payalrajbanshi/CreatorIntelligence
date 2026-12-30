
USE CreatorIntelligence;
GO

-- 1. Campaigns
IF OBJECT_ID('dbo.Campaigns', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Campaigns
    (
        Id UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT PK_Campaigns PRIMARY KEY
            DEFAULT NEWSEQUENTIALID(),

        CampaignName NVARCHAR(200) NOT NULL,
        Product NVARCHAR(500) NOT NULL,
        CampaignGoal NVARCHAR(MAX) NOT NULL,
        TargetAudience NVARCHAR(MAX) NOT NULL,

        KeyMessagesJson NVARCHAR(MAX) NOT NULL,
        RequiredDeliverablesJson NVARCHAR(MAX) NOT NULL,
        RestrictionsJson NVARCHAR(MAX) NOT NULL,

        CreatedAt DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        UpdatedAt DATETIME2 NULL
    );
END;
GO

-- 2. Campaign Analysis Results
IF OBJECT_ID('dbo.CampaignAnalysisResults', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CampaignAnalysisResults
    (
        Id UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT PK_CampaignAnalysisResults PRIMARY KEY
            DEFAULT NEWSEQUENTIALID(),

        CampaignId UNIQUEIDENTIFIER NOT NULL,
        CreatorId UNIQUEIDENTIFIER NOT NULL,

        CreatorProfileMarkdown NVARCHAR(MAX) NULL,
        CampaignIdeasMarkdown NVARCHAR(MAX) NULL,

        AnalysisStatus NVARCHAR(30) NOT NULL
            DEFAULT 'Completed',

        CreatedAt DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_CampaignAnalysisResults_Campaigns
            FOREIGN KEY (CampaignId)
            REFERENCES dbo.Campaigns(Id),

        CONSTRAINT FK_CampaignAnalysisResults_Creators
            FOREIGN KEY (CreatorId)
            REFERENCES dbo.Creators(Id),

        CONSTRAINT CK_CampaignAnalysisResults_Status
            CHECK (AnalysisStatus IN
                ('Pending', 'Processing', 'Completed', 'Failed'))
    );
END;
GO

-- 3. Campaign Evidence
IF OBJECT_ID('dbo.CampaignEvidence', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CampaignEvidence
    (
        Id UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT PK_CampaignEvidence PRIMARY KEY
            DEFAULT NEWSEQUENTIALID(),

        AnalysisResultId UNIQUEIDENTIFIER NOT NULL,

        VideoName NVARCHAR(200) NOT NULL,
        VideoFile NVARCHAR(500) NULL,

        RequestedStart FLOAT NOT NULL,
        RequestedEnd FLOAT NOT NULL,
        VideoDuration FLOAT NULL,

        VerificationStatus NVARCHAR(30) NOT NULL,

        ValidationErrorsJson NVARCHAR(MAX) NULL,
        TranscriptSegmentsJson NVARCHAR(MAX) NULL,

        CreatedAt DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_CampaignEvidence_AnalysisResults
            FOREIGN KEY (AnalysisResultId)
            REFERENCES dbo.CampaignAnalysisResults(Id),

        CONSTRAINT CK_CampaignEvidence_Timestamps
            CHECK (RequestedStart >= 0 AND RequestedEnd > RequestedStart),

        CONSTRAINT CK_CampaignEvidence_Status
            CHECK (VerificationStatus IN ('Verified', 'Invalid'))
    );
END;
GO

-- 4. Indexes for common lookups
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_CampaignAnalysisResults_CreatorId'
    AND object_id = OBJECT_ID('dbo.CampaignAnalysisResults')
)
BEGIN
    CREATE INDEX IX_CampaignAnalysisResults_CreatorId
    ON dbo.CampaignAnalysisResults(CreatorId);
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_CampaignEvidence_AnalysisResultId'
    AND object_id = OBJECT_ID('dbo.CampaignEvidence')
)
BEGIN
    CREATE INDEX IX_CampaignEvidence_AnalysisResultId
    ON dbo.CampaignEvidence(AnalysisResultId);
END;
GO

PRINT 'AI campaign tables created successfully.';
GO
