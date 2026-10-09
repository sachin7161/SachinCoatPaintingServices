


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

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAt DATETIME NULL
    );
END;