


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

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;