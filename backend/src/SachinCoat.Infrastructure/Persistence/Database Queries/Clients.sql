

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

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;