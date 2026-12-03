
CREATE DATABASE HospitalDB;

USE HospitalDB;

CREATE TABLE Ward
(
    WardID INT PRIMARY KEY,
    WardName VARCHAR(50) NOT NULL,
    Capacity INT NOT NULL,
    Occupied INT NOT NULL,
    CHECK (Capacity > 0)
);

CREATE TABLE Admission
(
    AdmissionID INT PRIMARY KEY,
    PatientName VARCHAR(100) NOT NULL,
    WardID INT NOT NULL,
    AdmissionDate DATETIME2 DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Admission_Ward
        FOREIGN KEY (WardID)
        REFERENCES Ward(WardID)
);
CREATE TABLE AdmissionAudit
(
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    AdmissionID INT,
    PatientName VARCHAR(100),
    WardID INT,
    ActionType VARCHAR(10),
    ActionDate DATETIME2 DEFAULT SYSDATETIME()
);

INSERT INTO Ward 
VALUES
(1, 'General Ward', 3,0),
(2, 'ICU', 2,0),
(3, 'Emergency Ward', 4,0),
(4, 'Children Ward', 3,0),
(5, 'Cardiology Ward', 2,2);

INSERT INTO Admission
(AdmissionID, PatientName, WardID)
VALUES
(101, 'Arun', 1),
(102, 'Bala', 1),
(103, 'Charan', 2),
(104, 'David', 2),
(105, 'Ezhil', 3),
(106, 'Gokul', 3),
(107, 'Hari', 4)

-- Task1.

CREATE OR ALTER TRIGGER trg_Wards_Occupied
ON Admission
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @WardID INT;
    DECLARE @Occupied INT;
    DECLARE @Capacity INT;
    DECLARE @AdmissionID INT;
    DECLARE @PatientName VARCHAR(100);

    SELECT
        @AdmissionID = AdmissionID,
        @PatientName = PatientName,
        @WardID = WardID
    FROM inserted;

    SELECT
        @Occupied = Occupied,
        @Capacity = Capacity
    FROM Ward
    WHERE WardID = @WardID;

    IF (@WardID IS NULL)
    BEGIN
        THROW 50001, 'No Ward is Found', 1;
    END;

    IF (@Occupied >= @Capacity)
    BEGIN
        THROW 50002, 'No Ward is Available', 1;
    END;

    INSERT INTO Admission
    (AdmissionID, PatientName, WardID)
    VALUES
    (@AdmissionID, @PatientName, @WardID);

    UPDATE Ward
    SET Occupied = Occupied + 1
    WHERE WardID = @WardID;

    INSERT INTO AdmissionAudit
    (AdmissionID, PatientName, WardID, ActionType)
    VALUES
    (@AdmissionID, @PatientName, @WardID, 'INSERT');

END;

-- Task 2.
CREATE OR ALTER TRIGGER trg_Admission_Audit
ON Admission
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT operation
    INSERT INTO AdmissionAudit
    (AdmissionID, PatientName, WardID, ActionType)
    SELECT
        AdmissionID,
        PatientName,
        WardID,
        'INSERT'
    FROM inserted i
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM deleted d
        WHERE d.AdmissionID = i.AdmissionID
    );

    -- DELETE operation
    INSERT INTO AdmissionAudit
    (AdmissionID, PatientName, WardID, ActionType)
    SELECT
        AdmissionID,
        PatientName,
        WardID,
        'DELETE'
    FROM deleted d
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM inserted i
        WHERE i.AdmissionID = d.AdmissionID
    );

    -- UPDATE operation
    INSERT INTO AdmissionAudit
    (AdmissionID, PatientName, WardID, ActionType)
    SELECT
        i.AdmissionID,
        i.PatientName,
        i.WardID,
        'UPDATE'
    FROM inserted i
    INNER JOIN deleted d
        ON i.AdmissionID = d.AdmissionID;

END;

-- Task 3.
INSERT INTO Admission
(AdmissionID, PatientName, WardID)
VALUES
(108, 'Ishan', 1),
(109, 'Dev', 3),
(110,'Madhesh',4),
(111,'Dinesh',5)

-- No Rows is added,rows affected are in triggers will not result in 
-- tables


-- Task 5.
DECLARE @WardName VARCHAR(50) = 'General Ward';

DECLARE @AdmissionCount INT;

DECLARE @SQL NVARCHAR(MAX);

SET @SQL = N'
    SELECT @Count = COUNT(*)
    FROM Admission A
    INNER JOIN Ward W
        ON A.WardID = W.WardID
    WHERE W.WardName = @Name;
';

EXEC sp_executesql
    @SQL,
    N'@Name VARCHAR(50), @Count INT OUTPUT',
    @Name = @WardName,
    @Count = @AdmissionCount OUTPUT;

SELECT @AdmissionCount AS TotalAdmissions;

