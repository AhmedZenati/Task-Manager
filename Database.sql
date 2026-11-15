CREATE DATABASE TaskManagerDb;
GO
USE TaskManagerDb;
GO
CREATE TABLE Tasks (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    DueDate     DATE NULL,
    IsDone      BIT NOT NULL DEFAULT 0
);
