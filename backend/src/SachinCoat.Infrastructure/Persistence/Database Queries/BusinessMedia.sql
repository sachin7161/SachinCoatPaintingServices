IF OBJECT_ID('BusinessMedia', 'U') IS NULL
BEGIN
    CREATE TABLE BusinessMedia
    (
        BusinessMediaId INT IDENTITY(1,1) PRIMARY KEY,

        BusinessProfileId INT NOT NULL,
        MediaFileId INT NOT NULL,

        MediaType VARCHAR(50) NULL,

        Caption VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL DEFAULT 0,

        IsFeatured BIT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('BusinessMedia', 'IsActive') IS NULL
    ALTER TABLE BusinessMedia ADD IsActive BIT NOT NULL DEFAULT 1;
IF COL_LENGTH('BusinessMedia', 'IsDeleted') IS NULL
    ALTER TABLE BusinessMedia ADD IsDeleted BIT NOT NULL DEFAULT 0;