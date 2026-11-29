IF OBJECT_ID('Services', 'U') IS NULL
BEGIN
    CREATE TABLE Services
    (
        ServiceId INT IDENTITY(1,1) PRIMARY KEY,

        ServiceName VARCHAR(150) NOT NULL,
        Description VARCHAR(1000) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;
-- Add IsDeleted if the table already exists
IF OBJECT_ID('Services', 'U') IS NOT NULL
   AND COL_LENGTH('Services', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Services
    ADD IsDeleted BIT NOT NULL DEFAULT 0;
END;