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

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;