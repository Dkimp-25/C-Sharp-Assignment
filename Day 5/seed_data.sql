USE HospitalDB
--Seed Parent Tables First (Required for FK)
INSERT INTO Departments (DepartmentName)
VALUES ('Cardiology'), ('Orthopedics'), ('General Medicine')

INSERT INTO Doctors (DoctorName, DepartmentID)
VALUES ('Dr. Arun Kumar', 1), ('Dr. Priya Nair', 2), ('Dr. Karthik Raja', 3)

INSERT INTO Patients (PatientName, Address, Phone)
VALUES 
    ('Ramesh Babu', '12 Anna Nagar, Chennai', '9876543210'),
    ('Meena Sundaram', '45 Gandhi Puram, Kovai', '9876543211'),
    ('Suresh Kumar', '78 KK Nagar, Madurai', '9876543212')

SELECT * FROM Departments --order by DepartmentID

SELECT * FROM Doctors

SELECT * FROM Patients
--INSERT with OUTPUT
INSERT INTO Visits (VisitID, PatientID, DoctorID, VisitDate, Diagnosis, Prescription)
OUTPUT 
    inserted.VisitID, 
    inserted.Diagnosis, 
    inserted.Status AS DefaultStatus -- Auto-prints 'OPEN'
VALUES 
    (101, 1, 1, '2026-11-15', 'Hypertension', 'Amlodipine 5mg'),
    (102, 2, 2, '2026-11-16', 'Knee Pain', 'Ibuprofen 400mg')
--UPDATE with OUTPUT
UPDATE Visits
SET Status = 'CLOSED',
    Prescription = 'Amlodipine 5mg + Diet'
OUTPUT 
    deleted.VisitID,
    deleted.Status AS OldStatus,
    inserted.Status AS NewStatus,
    inserted.Prescription AS UpdatedPrescription
WHERE VisitID = 101
--DELETE with OUTPUT
DELETE FROM Visits
OUTPUT 
    deleted.VisitID, 
    deleted.Diagnosis AS DeletedDiagnosis, 
    deleted.Status
WHERE VisitID = 102
--IDEMPOTENT MERGE
-- 1. Create & Load Daily Feed Table
CREATE TABLE DailyVisitStaging (
    VisitID INT PRIMARY KEY,
    PatientID INT,
    DoctorID INT,
    VisitDate DATE,
    Diagnosis VARCHAR(255),
    Prescription VARCHAR(255),
    Status VARCHAR(20)
)

INSERT INTO DailyVisitStaging VALUES
    (101, 1, 1, '2026-11-15', 'Hypertension', 'Amlodipine 10mg', 'CLOSED'), -- Existing -> Update
    (103, 2, 2, '2026-11-17', 'Ankle Sprain', 'Rest + Ice', 'OPEN')      -- New -> Insert

-- 2. Simple MERGE Query (Safe to run multiple times)
MERGE Visits AS T
USING DailyVisitStaging AS S
ON T.VisitID = S.VisitID

WHEN MATCHED THEN
    UPDATE SET 
        T.Diagnosis = S.Diagnosis,
        T.Prescription = S.Prescription,
        T.Status = S.Status

WHEN NOT MATCHED THEN
    INSERT (VisitID, PatientID, DoctorID, VisitDate, Diagnosis, Prescription, Status)
    VALUES (S.VisitID, S.PatientID, S.DoctorID, S.VisitDate, S.Diagnosis, S.Prescription, S.Status)

OUTPUT $action AS Action, inserted.VisitID, inserted.Diagnosis, inserted.Status;
