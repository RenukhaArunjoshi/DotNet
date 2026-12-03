IF DB_ID(N'LoanLearningDb') IS NULL
    CREATE DATABASE LoanLearningDb;
GO
USE LoanLearningDb;
GO
IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Loans (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        Amount DECIMAL(12,2) NOT NULL CHECK (Amount BETWEEN 0.01 AND 1000000),
        TermMonths INT NOT NULL CHECK (TermMonths BETWEEN 1 AND 360),
        Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Pending','Approved','Rejected')),
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Loans (CustomerName,Email,Amount,TermMonths,Status)
    VALUES (N'Alex Example',N'alex@example.test',12000,36,N'Pending'),
           (N'Jamie Sample',N'jamie@example.test',8000,24,N'Approved');
END;
GO
SELECT * FROM dbo.Loans;
GO
