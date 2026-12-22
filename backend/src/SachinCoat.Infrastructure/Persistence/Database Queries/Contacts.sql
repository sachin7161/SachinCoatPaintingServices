IF OBJECT_ID('Contacts', 'U') IS NULL
BEGIN
    CREATE TABLE Contacts
    (
        ContactId INT IDENTITY(1,1) PRIMARY KEY,

        Name VARCHAR(150) NOT NULL,
        Phone VARCHAR(20) NULL,
        Email VARCHAR(200) NULL,

        Subject VARCHAR(300) NULL,
        Message VARCHAR(MAX) NOT NULL,

        Status VARCHAR(50) NOT NULL DEFAULT 'New',
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;

-- Add IsDeleted if table already exists
IF OBJECT_ID('Contacts', 'U') IS NOT NULL
   AND COL_LENGTH('Contacts', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Contacts
    ADD IsDeleted BIT NOT NULL DEFAULT 0;
END;

IF COL_LENGTH('Contacts', 'IsActive') IS NULL
BEGIN
    ALTER TABLE Contacts
    ADD IsActive BIT NOT NULL DEFAULT 1;
END;