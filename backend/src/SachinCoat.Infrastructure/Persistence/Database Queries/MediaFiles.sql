
IF OBJECT_ID('MediaFiles', 'U') IS NULL
BEGIN
    CREATE TABLE MediaFiles
    (
        MediaFileId INT IDENTITY(1,1) PRIMARY KEY,

        FileName VARCHAR(255) NOT NULL,
        FileUrl VARCHAR(1000) NOT NULL,

        FileType VARCHAR(100) NULL,
        FileSize BIGINT NULL,

        UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
		UpdateAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;