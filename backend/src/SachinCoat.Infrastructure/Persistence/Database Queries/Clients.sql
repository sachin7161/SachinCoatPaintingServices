IF OBJECT_ID('Clients', 'U') IS NULL
BEGIN
    CREATE TABLE Clients
    (
        ClientId INT IDENTITY(1,1) PRIMARY KEY,

        FullName VARCHAR(150) NOT NULL,
        Phone VARCHAR(20) NOT NULL,
        Email VARCHAR(200) NULL,

        LocationId INT NULL,

        Notes VARCHAR(1000) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;

-- Add IsDeleted column if table already exists
IF OBJECT_ID('Clients', 'U') IS NOT NULL
   AND COL_LENGTH('Clients', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Clients
    ADD IsDeleted BIT NOT NULL DEFAULT 0;
END;