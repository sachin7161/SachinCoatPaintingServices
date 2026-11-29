

IF OBJECT_ID('Pincodes', 'U') IS NULL
BEGIN
    CREATE TABLE Pincodes
    (
        PincodeId INT IDENTITY(1,1) PRIMARY KEY,
        CityId INT NOT NULL,
        AreaId INT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAt DATETIME NULL,
        PincodeValue  VARCHAR(100) NULL,
    );
END;