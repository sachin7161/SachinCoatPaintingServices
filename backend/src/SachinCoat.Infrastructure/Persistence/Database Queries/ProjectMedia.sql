IF OBJECT_ID('ProjectMedia', 'U') IS NULL
BEGIN
    CREATE TABLE ProjectMedia
    (
        ProjectMediaId INT IDENTITY(1,1) PRIMARY KEY,

        ProjectId INT NOT NULL,
        MediaFileId INT NOT NULL,

        MediaType VARCHAR(50) NULL,
        Caption VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL DEFAULT 0,
        IsFeatured BIT NOT NULL DEFAULT 0,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('ProjectMedia', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE ProjectMedia
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_ProjectMedia_IsDeleted DEFAULT 0;
END;
