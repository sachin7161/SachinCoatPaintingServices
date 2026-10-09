


IF OBJECT_ID('WorkerLocationLogs', 'U') IS NULL
BEGIN
    CREATE TABLE WorkerLocationLogs
    (
        WorkerLocationLogId BIGINT IDENTITY(1,1) PRIMARY KEY,

        WorkerId INT NOT NULL,

        Latitude DECIMAL(10,7) NOT NULL,
        Longitude DECIMAL(10,7) NOT NULL,

        AccuracyMeters DECIMAL(10,2) NULL,

        RecordedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdatedAT DATETIME NULL,

        IsActive BIT NOT NULL DEFAULT 1
    );
END;