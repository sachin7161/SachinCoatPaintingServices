IF OBJECT_ID('Projects', 'U') IS NULL
BEGIN
    CREATE TABLE Projects
    (
        ProjectId INT IDENTITY(1,1) PRIMARY KEY,

        ClientId INT NOT NULL,
        ServiceId INT NOT NULL,
        LocationId INT NOT NULL,

        ProjectName VARCHAR(200) NOT NULL,
        Description VARCHAR(MAX) NULL,

        StartDate DATE NULL,
        EndDate DATE NULL,

        Status VARCHAR(50) NOT NULL DEFAULT 'Pending',

        EstimatedAmount DECIMAL(18,2) NULL,
        FinalAmount DECIMAL(18,2) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('Projects', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Projects
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_Projects_IsDeleted DEFAULT 0;
END;

IF COL_LENGTH('Projects', 'ImageUrl') IS NULL
BEGIN
    ALTER TABLE Projects
    ADD ImageUrl VARCHAR(500) NULL;
END;