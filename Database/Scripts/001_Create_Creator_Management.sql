
USE CreatorIntelligence;
GO


-- 1. CREATORS
-- Stores basic creator account information


CREATE TABLE dbo.Creators
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_Creators PRIMARY KEY
        DEFAULT NEWSEQUENTIALID(),

    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    Username NVARCHAR(100) NOT NULL,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Creators_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2 NULL,

    CONSTRAINT UQ_Creators_Email UNIQUE (Email),
    CONSTRAINT UQ_Creators_Username UNIQUE (Username)
);
GO



-- 2. CREATOR PROFILES
-- One profile per creator
CREATE TABLE dbo.CreatorProfiles
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_CreatorProfiles PRIMARY KEY
        DEFAULT NEWSEQUENTIALID(),

    CreatorId UNIQUEIDENTIFIER NOT NULL,

    Bio NVARCHAR(1000) NULL,
    ExperienceLevel NVARCHAR(30) NOT NULL,
    PreferredFormat NVARCHAR(50) NULL,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_CreatorProfiles_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2 NULL,

    CONSTRAINT UQ_CreatorProfiles_CreatorId
        UNIQUE (CreatorId),

    CONSTRAINT FK_CreatorProfiles_Creators
        FOREIGN KEY (CreatorId)
        REFERENCES dbo.Creators(Id),

    CONSTRAINT CK_CreatorProfiles_ExperienceLevel
        CHECK (
            ExperienceLevel IN
            ('Beginner', 'Intermediate', 'Experienced')
        )
);
GO

-- 3. CREATOR NICHES
-- Multiple niches per creator


CREATE TABLE dbo.CreatorNiches
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_CreatorNiches PRIMARY KEY
        DEFAULT NEWSEQUENTIALID(),

    CreatorId UNIQUEIDENTIFIER NOT NULL,
    NicheName NVARCHAR(100) NOT NULL,

    CONSTRAINT FK_CreatorNiches_Creators
        FOREIGN KEY (CreatorId)
        REFERENCES dbo.Creators(Id),

    CONSTRAINT UQ_CreatorNiches_Creator_Niche
        UNIQUE (CreatorId, NicheName)
);
GO



-- 4. CREATOR CONTENT STYLES
-- Multiple content styles per creator


CREATE TABLE dbo.CreatorContentStyles
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_CreatorContentStyles PRIMARY KEY
        DEFAULT NEWSEQUENTIALID(),

    CreatorId UNIQUEIDENTIFIER NOT NULL,
    StyleName NVARCHAR(100) NOT NULL,

    CONSTRAINT FK_CreatorContentStyles_Creators
        FOREIGN KEY (CreatorId)
        REFERENCES dbo.Creators(Id),

    CONSTRAINT UQ_CreatorContentStyles_Creator_Style
        UNIQUE (CreatorId, StyleName)
);
GO



-- 5. CREATOR PREFERENCES
-- Stores flexible creator preferences


CREATE TABLE dbo.CreatorPreferences
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_CreatorPreferences PRIMARY KEY
        DEFAULT NEWSEQUENTIALID(),

    CreatorId UNIQUEIDENTIFIER NOT NULL,
    PreferenceType NVARCHAR(100) NOT NULL,
    PreferenceValue NVARCHAR(500) NOT NULL,

    CONSTRAINT FK_CreatorPreferences_Creators
        FOREIGN KEY (CreatorId)
        REFERENCES dbo.Creators(Id),

    CONSTRAINT UQ_CreatorPreferences_Creator_Preference
        UNIQUE (CreatorId, PreferenceType, PreferenceValue)
);
GO



 6. VERIFICATION


SELECT
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO



 7. VERIFY FOREIGN KEY RELATIONSHIPS
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable
FROM sys.foreign_keys fk
WHERE fk.name LIKE 'FK_Creator%'
ORDER BY TableName;
GO
