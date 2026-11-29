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
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('Workers', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Workers
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_Workers_IsDeleted DEFAULT 0;
END;