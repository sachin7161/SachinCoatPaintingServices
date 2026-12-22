IF OBJECT_ID('BusinessProfiles', 'U') IS NULL
BEGIN
    CREATE TABLE BusinessProfiles
    (
        BusinessProfileId INT IDENTITY(1,1) PRIMARY KEY,

        BusinessName VARCHAR(200) NOT NULL,
        Tagline VARCHAR(300) NULL,

        Phone VARCHAR(20) NULL,
        WhatsApp VARCHAR(20) NULL,
        Email VARCHAR(200) NULL,

        LocationId INT NULL,
        Address VARCHAR(500) NULL,

        About VARCHAR(MAX) NULL,

        Website VARCHAR(500) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('BusinessProfiles', 'LocationId') IS NULL
    ALTER TABLE BusinessProfiles ADD LocationId INT NULL;