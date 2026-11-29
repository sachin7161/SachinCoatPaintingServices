IF OBJECT_ID('WorkerAssignments', 'U') IS NULL
BEGIN
    CREATE TABLE WorkerAssignments
    (
        WorkerAssignmentId INT IDENTITY(1,1) PRIMARY KEY,
        ProjectId INT NOT NULL,
        WorkerId INT NOT NULL,
        AssignedDate DATETIME NOT NULL DEFAULT GETDATE(),
        IsPrimaryWorker BIT NOT NULL DEFAULT 0,
        Notes VARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0
    );
END;

IF COL_LENGTH('WorkerAssignments', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE WorkerAssignments
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_WorkerAssignments_IsDeleted DEFAULT 0;
END;