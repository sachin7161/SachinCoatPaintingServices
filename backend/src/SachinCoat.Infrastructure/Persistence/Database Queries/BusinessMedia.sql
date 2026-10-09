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

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAt DATETIME NULL
    );
END;