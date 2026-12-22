


IF OBJECT_ID('Locations', 'U') IS NULL
BEGIN
    CREATE TABLE Locations
    (
        LocationId INT IDENTITY(1,1) PRIMARY KEY,

        Address VARCHAR(500) NOT NULL,

        CityId INT NOT NULL,
        AreaId INT NULL,
        PincodeId INT NULL,

        Latitude DECIMAL(10,7) NULL,
        Longitude DECIMAL(10,7) NULL,

        GoogleMapsUrl VARCHAR(1000) NULL,

        LocationAccuracy DECIMAL(10,2) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('Locations', 'IsActive') IS NULL
    ALTER TABLE Locations ADD IsActive BIT NOT NULL DEFAULT 1;
IF COL_LENGTH('Locations', 'IsDeleted') IS NULL
    ALTER TABLE Locations ADD IsDeleted BIT NOT NULL DEFAULT 0;

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_BusinessProfiles_Locations'
)
BEGIN
    ALTER TABLE BusinessProfiles
    ADD CONSTRAINT FK_BusinessProfiles_Locations
    FOREIGN KEY (LocationId) REFERENCES Locations(LocationId);
END;