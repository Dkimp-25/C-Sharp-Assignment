Create database HospitalDb
--Departments Table
CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName VARCHAR(100) NOT NULL UNIQUE
)
--Doctors Table
CREATE TABLE Doctors (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    DoctorName VARCHAR(100) NOT NULL,
    DepartmentID INT NOT NULL FOREIGN KEY REFERENCES Departments(DepartmentID)
)
--Patients Table
CREATE TABLE Patients (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    PatientName VARCHAR(100) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    Phone VARCHAR(15) UNIQUE
)
--Visits Table with DEFAULT 'OPEN' & CHECK on VisitDate
CREATE TABLE Visits (
    VisitID INT PRIMARY KEY,
    PatientID INT NOT NULL FOREIGN KEY REFERENCES Patients(PatientID),
    DoctorID INT NOT NULL FOREIGN KEY REFERENCES Doctors(DoctorID),
    VisitDate DATE NOT NULL CHECK (VisitDate <= CAST(GETDATE() AS DATE)), -- Check constraint
    Diagnosis VARCHAR(255) NOT NULL,
    Prescription VARCHAR(255),
    Status VARCHAR(20) NOT NULL DEFAULT 'OPEN' -- Default value 'OPEN'
)
--Billing Table
CREATE TABLE Billing (
    BillID INT IDENTITY(1,1) PRIMARY KEY,
    VisitID INT NOT NULL UNIQUE FOREIGN KEY REFERENCES Visits(VisitID),
    BillAmount DECIMAL(10, 2) NOT NULL CHECK (BillAmount >= 0),
    PaymentStatus VARCHAR(20) NOT NULL DEFAULT 'PENDING'
)
