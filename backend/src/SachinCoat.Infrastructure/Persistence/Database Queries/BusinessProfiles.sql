-- ============================================================
-- 1. BusinessProfile
-- ============================================================

IF OBJECT_ID('BusinessProfiles', 'U') IS NULL
BEGIN
    CREATE TABLE BusinessProfiles
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,

        BusinessName VARCHAR(200) NOT NULL,
        Tagline VARCHAR(300) NULL,
        Description VARCHAR(MAX) NULL,

        PhoneNumber VARCHAR(20) NULL,
        WhatsAppNumber VARCHAR(20) NULL,
        Email VARCHAR(200) NULL,

        Address VARCHAR(500) NULL,
        City VARCHAR(100) NULL,
        State VARCHAR(100) NULL,
        Pincode VARCHAR(10) NULL,

        GoogleMapsUrl VARCHAR(500) NULL,
        FacebookUrl VARCHAR(500) NULL,
        InstagramUrl VARCHAR(500) NULL,

        LogoUrl VARCHAR(500) NULL,
        CoverImageUrl VARCHAR(500) NULL,

        IsActive BIT NOT NULL DEFAULT 1,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME  NULL
    );
END
