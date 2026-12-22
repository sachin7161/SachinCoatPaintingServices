IF OBJECT_ID('Enquiries', 'U') IS NULL
BEGIN
    CREATE TABLE Enquiries
    (
        EnquiryId INT IDENTITY(1,1) PRIMARY KEY,

        ClientId INT NULL,
        ServiceId INT NULL,
        LocationId INT NULL,

        Name VARCHAR(150) NOT NULL,
        Phone VARCHAR(20) NOT NULL,
        Email VARCHAR(200) NULL,

        Message VARCHAR(MAX) NULL,

        Status VARCHAR(50) NOT NULL DEFAULT 'New',
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;


-- Add IsDeleted if table already exists
IF OBJECT_ID('Enquiries', 'U') IS NOT NULL
   AND COL_LENGTH('Enquiries', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Enquiries
    ADD IsDeleted BIT NOT NULL DEFAULT 0;
END;

IF COL_LENGTH('Enquiries', 'IsActive') IS NULL
BEGIN
    ALTER TABLE Enquiries
    ADD IsActive BIT NOT NULL DEFAULT 1;
END;
