use master
--Identify System Databases & Physical Files (.mdf, .ldf)
SELECT name AS SystemDB FROM sys.databases WHERE database_id <= 4

SELECT DB_NAME(database_id) AS DBName, name AS LogicalName, type_desc, physical_name 
FROM sys.master_files 
WHERE DB_NAME(database_id) = 'HospitalDB'
--Create, Rename, and Drop a User-Defined Database
CREATE DATABASE DemoHospitalDB

ALTER DATABASE DemoHospitalDB MODIFY NAME = NewHospitalDB

DROP DATABASE NewHospitalDB
--Take a Full Backup of HospitalDB
BACKUP DATABASE HospitalDB
TO DISK = 'D:\Hexaware Training\Assignments\Day 5\SQL Backups\HospitalDB.bak'
WITH FORMAT
--Restore Backup Under Another Name (HospitalDB_Copy)
RESTORE DATABASE HospitalDB_Copy
FROM DISK = 'D:\Hexaware Training\Assignments\Day 5\SQL Backups\HospitalDB.bak'
WITH 
    MOVE 'HospitalDB' TO 'D:\Hexaware Training\Assignments\Day 5\SQL Backups\HospitalDB_Copy.mdf',
    MOVE 'HospitalDB_log' TO 'D:\Hexaware Training\Assignments\Day 5\SQL Backups\HospitalDB_Copy_log.ldf',
    REPLACE,
    RECOVERY