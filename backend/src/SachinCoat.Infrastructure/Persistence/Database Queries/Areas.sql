

IF OBJECT_ID('Areas', 'U') IS NULL
BEGIN
    CREATE TABLE Areas
    (
        AreaId INT IDENTITY(1,1) PRIMARY KEY,
        CityId INT NOT NULL,
        AreaName VARCHAR(150) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('Areas', 'IsDeleted') IS NULL
    ALTER TABLE Areas ADD IsDeleted BIT NOT NULL DEFAULT 0;