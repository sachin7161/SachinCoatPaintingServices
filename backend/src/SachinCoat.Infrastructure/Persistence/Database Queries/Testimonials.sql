IF OBJECT_ID('Testimonials', 'U') IS NULL
BEGIN
    CREATE TABLE Testimonials
    (
        TestimonialId INT IDENTITY(1,1) PRIMARY KEY,
        ClientId INT NULL,
        ClientName VARCHAR(150) NOT NULL,
        Rating INT NULL,
        Review VARCHAR(2000) NOT NULL,
        IsApproved BIT NOT NULL DEFAULT 0,
        IsFeatured BIT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdateAt DATETIME NULL,
        UpdatedAt DATETIME NULL
    );
END;

IF COL_LENGTH('Testimonials', 'UpdatedAt') IS NULL
    ALTER TABLE Testimonials ADD UpdatedAt DATETIME NULL;

IF COL_LENGTH('Testimonials', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE Testimonials
    ADD IsDeleted BIT NOT NULL
        CONSTRAINT DF_Testimonials_IsDeleted DEFAULT 0;
END;