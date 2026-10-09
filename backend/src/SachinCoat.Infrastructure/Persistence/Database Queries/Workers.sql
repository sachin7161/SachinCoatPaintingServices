

IF OBJECT_ID('Workers', 'U') IS NULL
BEGIN
    CREATE TABLE Workers
    (
        WorkerId INT IDENTITY(1,1) PRIMARY KEY,

        FullName VARCHAR(150) NOT NULL,
        Phone VARCHAR(20) NOT NULL,

        Email VARCHAR(200) NULL,

        Specialization VARCHAR(300) NULL,

        ExperienceYears INT NULL,

        IsAvailable BIT NOT NULL DEFAULT 1,
        IsActive BIT NOT NULL DEFAULT 1,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;