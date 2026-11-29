IF OBJECT_ID('WorkerServiceAreas', 'U') IS NULL
BEGIN
    CREATE TABLE WorkerServiceAreas
    (
        WorkerServiceAreaId INT IDENTITY(1,1) PRIMARY KEY,
        WorkerId INT NOT NULL,
        CityId INT NOT NULL,
        AreaId INT NULL,
        PincodeId INT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL,
        IsDeleted BIT NOT NULL DEFAULT 0
    );
END;

IF COL_LENGTH('WorkerServiceAreas', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE WorkerServiceAreas
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_WorkerServiceAreas_IsDeleted DEFAULT 0;
END;