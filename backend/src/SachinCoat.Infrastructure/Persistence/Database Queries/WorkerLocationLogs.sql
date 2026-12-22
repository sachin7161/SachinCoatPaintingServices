
IF OBJECT_ID('dbo.WorkerLocationLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkerLocationLogs
    (
        WorkerLocationLogId BIGINT IDENTITY(1,1) PRIMARY KEY,
        WorkerId INT NOT NULL,
        Latitude DECIMAL(10,7) NOT NULL,
        Longitude DECIMAL(10,7) NOT NULL,
        AccuracyMeters DECIMAL(10,2) NULL,
        RecordedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0
    );
END;

IF COL_LENGTH('dbo.WorkerLocationLogs', 'UpdatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.WorkerLocationLogs
    ADD UpdatedAt DATETIME NULL;
END;

IF COL_LENGTH('dbo.WorkerLocationLogs', 'CreatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.WorkerLocationLogs
    ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();
END;

IF COL_LENGTH('dbo.WorkerLocationLogs', 'IsActive') IS NULL
BEGIN
    ALTER TABLE dbo.WorkerLocationLogs
    ADD IsActive BIT NOT NULL DEFAULT 1;
END;

IF COL_LENGTH('dbo.WorkerLocationLogs', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.WorkerLocationLogs
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_WorkerLocationLogs_IsDeleted DEFAULT 0;
END;
