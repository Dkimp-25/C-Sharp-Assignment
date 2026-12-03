CREATE DATABASE TelecomDB1;
GO

USE TelecomDB1;
GO

CREATE TABLE Subscribers
(
    SubscriberID INT IDENTITY(1,1) PRIMARY KEY,
    SubscriberName VARCHAR(100) NOT NULL,
    MobileNumber VARCHAR(15) NOT NULL UNIQUE,
    Email VARCHAR(100),
    AccountType VARCHAR(10) NOT NULL,
    Balance DECIMAL(10,2) DEFAULT 0,
    PlanID INT,
    ActivationDate DATE,
    ValidityEndDate DATE,

    CONSTRAINT CHK_AccountType
    CHECK (AccountType IN ('Prepaid', 'Postpaid'))
);
CREATE TABLE RechargePlans
(
    PlanID INT PRIMARY KEY,
    PlanName VARCHAR(50) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    ValidityDays INT NOT NULL,
    DataLimitGB DECIMAL(5,2),

    CONSTRAINT CHK_PlanAmount
    CHECK (Amount > 0),

    CONSTRAINT CHK_Validity
    CHECK (ValidityDays > 0)
);
CREATE TABLE RechargeHistory
(
    RechargeID INT IDENTITY(1,1) PRIMARY KEY,
    SubscriberID INT NOT NULL,
    PlanID INT NOT NULL,
    RechargeAmount DECIMAL(10,2) NOT NULL,
    RechargeDate DATETIME2 DEFAULT SYSDATETIME(),

    FOREIGN KEY (SubscriberID)
    REFERENCES Subscribers(SubscriberID),

    FOREIGN KEY (PlanID)
    REFERENCES RechargePlans(PlanID),

    CHECK (RechargeAmount > 0)
);
CREATE TABLE Notifications
(
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    SubscriberID INT NOT NULL,
    Message VARCHAR(250),
    NotificationDate DATETIME2 DEFAULT SYSDATETIME(),
    IsSent BIT DEFAULT 0,

    FOREIGN KEY (SubscriberID)
    REFERENCES Subscribers(SubscriberID)
);
INSERT INTO RechargePlans
(PlanID, PlanName, Amount, ValidityDays, DataLimitGB)
VALUES
(101, 'Basic Plan', 99, 28, 1.5),
(102, 'Smart Plan', 199, 28, 2.0),
(103, 'Premium Plan', 299, 56, 2.5),
(104, 'Unlimited Plan', 499, 84, 3.0);
INSERT INTO Subscribers
(SubscriberName, MobileNumber, Email, AccountType,
 Balance, PlanID, ActivationDate, ValidityEndDate)
VALUES
('Arun', '9876543210', 'arun@gmail.com',
 'Prepaid', 30, 101, '2026-10-20', '2026-11-17'),

('Bala', '9876543211', 'bala@gmail.com',
 'Prepaid', 150, 102, '2026-11-01', '2026-11-29'),

('Charan', '9876543212', 'charan@gmail.com',
 'Prepaid', 45, 103, '2026-10-15', '2026-12-10'),

('Deepa', '9876543213', 'deepa@gmail.com',
 'Postpaid', 0, NULL, '2026-09-01', NULL),

('Ezhil', '9876543214', 'ezhil@gmail.com',
 'Prepaid', 20, 101, '2026-11-10', '2026-12-08'),

('Farhan', '9876543215', 'farhan@gmail.com',
 'Postpaid', 0, NULL, '2026-08-01', NULL);

 INSERT INTO RechargeHistory
(SubscriberID, PlanID, RechargeAmount, RechargeDate)
VALUES
(1, 101, 99, '2026-10-20'),
(1, 102, 199, '2026-10-25'),
(1, 101, 99, '2026-11-01'),
(1, 103, 299, '2026-11-05'),
(1, 101, 99, '2026-11-10'),
(1, 102, 199, '2026-11-15'),

(2, 102, 199, '2026-11-01'),
(2, 103, 299, '2026-11-10'),

(3, 103, 299, '2026-10-15'),
(3, 101, 99, '2026-11-05'),

(5, 101, 99, '2026-11-10');

SELECT * FROM Subscribers;
SELECT * FROM RechargePlans;
SELECT * FROM RechargeHistory;
SELECT * FROM Notifications;


-- Task 1.
create view vw_Prepaid_User
as
select SubscriberID,SubscriberName,Email,Balance
from Subscribers
where AccountType='Prepaid';

select * from vw_Prepaid_User

create view  vw_RechargeSummary
as
select s.SubscriberID,s.SubscriberName,s.AccountType,
sum(rh.RechargeAmount) as total_amount,
count(rh.SubscriberID) as total_payment
from Subscribers s
inner join RechargeHistory rh on s.SubscriberID=rh.SubscriberID
group by s.SubscriberID,s.SubscriberName,s.AccountType
having s.AccountType='Prepaid';

select * from vw_RechargeSummary

USE TelecomDB1;
GO

-- ==========================================
-- TASK 2: STORED PROCEDURE FOR RECHARGE
-- ==========================================
CREATE OR ALTER PROCEDURE dbo.usp_Recharge
    @SubscriberId INT,
    @PlanId INT,
    @Amount DECIMAL(10,2),
    @NewBalance DECIMAL(10,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AvailablePlanAmount DECIMAL(10,2);
    DECLARE @ValidityDays INT;

    SET @NewBalance = NULL;

    BEGIN TRY
        -- 1. Validate amount > 0
        IF @Amount <= 0
        BEGIN
            THROW 50001, 'Amount must be greater than zero.', 1;
        END;

        -- 2. Validate plan & get Amount + ValidityDays (Matches your RechargePlans table)
        SELECT 
            @AvailablePlanAmount = Amount,
            @ValidityDays = ValidityDays
        FROM dbo.RechargePlans
        WHERE PlanID = @PlanId;

        IF @AvailablePlanAmount IS NULL
        BEGIN
            THROW 50002, 'Invalid recharge plan.', 1;
        END;

        IF @Amount <> @AvailablePlanAmount
        BEGIN
            THROW 50003, 'Recharge amount does not match plan amount.', 1;
        END;

        -- 3. Validate Prepaid subscriber
        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Subscribers
            WHERE SubscriberID = @SubscriberId
              AND AccountType = 'Prepaid'
        )
        BEGIN
            THROW 50004, 'Prepaid subscriber not found (or subscriber is Postpaid).', 1;
        END;

        BEGIN TRANSACTION;

            -- 4. Update Balance, PlanID, and ValidityEndDate
            UPDATE dbo.Subscribers
            SET Balance = Balance + @Amount,
                PlanID = @PlanId,
                ValidityEndDate = DATEADD(DAY, @ValidityDays, 
                    CASE 
                        WHEN ValidityEndDate IS NULL OR ValidityEndDate < CAST(GETDATE() AS DATE) 
                        THEN CAST(GETDATE() AS DATE) 
                        ELSE ValidityEndDate 
                    END)
            WHERE SubscriberID = @SubscriberId;

            -- 5. Insert into RechargeHistory (Matches your exact columns)
            INSERT INTO dbo.RechargeHistory
            (
                SubscriberID,
                PlanID,
                RechargeAmount,
                RechargeDate
            )
            VALUES
            (
                @SubscriberId,
                @PlanId,
                @Amount,
                SYSDATETIME()
            );

            -- 6. Fetch updated balance for OUTPUT parameter
            SELECT @NewBalance = Balance
            FROM dbo.Subscribers
            WHERE SubscriberID = @SubscriberId;

        COMMIT TRANSACTION;

        RETURN 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @NewBalance = NULL;
        SELECT ERROR_MESSAGE() AS ErrorMessage;

        RETURN 0;
    END CATCH
END;
GO

-- ==========================================
-- TEST CASE 1: VALID RECHARGE (Arun ID=1, Plan 102 = Rs.199)
-- ==========================================
DECLARE @Balance DECIMAL(10,2);
DECLARE @Result INT;

EXEC @Result = dbo.usp_Recharge
    @SubscriberId = 1,
    @PlanId = 102,
    @Amount = 199.00,
    @NewBalance = @Balance OUTPUT;

PRINT 'Status: ' + CAST(@Result AS VARCHAR(10));
PRINT 'New Balance: ' + ISNULL(CAST(@Balance AS VARCHAR(20)), 'NULL');

SELECT * FROM dbo.Subscribers WHERE SubscriberID = 1;
GO

-- ==========================================
-- TEST CASE 2: INVALID RECHARGE ROLLBACK (Postpaid User ID=4 or Wrong Amount)
-- ==========================================
DECLARE @Balance2 DECIMAL(10,2);
DECLARE @Result2 INT;

EXEC @Result2 = dbo.usp_Recharge
    @SubscriberId = 4, -- Deepa is Postpaid -> Throws error & returns 0!
    @PlanId = 102,
    @Amount = 199.00,
    @NewBalance = @Balance2 OUTPUT;

PRINT 'Status: ' + CAST(@Result2 AS VARCHAR(10));
PRINT 'New Balance: ' + ISNULL(CAST(@Balance2 AS VARCHAR(20)), 'NULL');
GO
-- Task 3.
CREATE FUNCTION fn_ValidityDaysLeft
(
    @SubscriberID INT
)
RETURNS INT
AS
BEGIN

    DECLARE @remainingDays INT;
    DECLARE @validityDate DATE;

    SELECT @validityDate = ValidityEndDate
    FROM Subscribers
    WHERE SubscriberID = @SubscriberID;


    SET @remainingDays =
        DATEDIFF(
            DAY,
            CAST(GETDATE() AS DATE),
            @validityDate
        );

    IF @remainingDays < 0
        SET @remainingDays = 0;

    RETURN @remainingDays;

END;

SELECT dbo.fn_ValidityDaysLeft(2) AS RemainingDays;

CREATE FUNCTION fn_LastFiveRecharges
(
    @SubscriberID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT TOP 5
        RechargeID,
        SubscriberID,
        PlanID,
        RechargeAmount,
        cast(RechargeDate as date) as RechargeDate
    FROM RechargeHistory
    WHERE SubscriberID = @SubscriberID
    ORDER BY RechargeDate DESC, RechargeID DESC
);
GO
SELECT * from dbo.fn_LastFiveRecharges(2) AS Top_5_Recent_Recharges

-- Task 4.
-- Cursor
USE TelecomDB1;
GO

-- ==========================================
-- PART A: USING CURSOR (Row-by-Row)
-- ==========================================
TRUNCATE TABLE Notifications;

DECLARE @START_TIME DATETIME2(7) = SYSDATETIME();
DECLARE @END_TIME DATETIME2(7);

DECLARE @SubscriberID INT;
DECLARE @SubscriberName VARCHAR(100);
DECLARE @Balance DECIMAL(10,2);
DECLARE @CursorCount INT = 0;

DECLARE SubscriberCursor CURSOR FOR
SELECT SubscriberID, SubscriberName, Balance
FROM Subscribers
WHERE Balance < 50;

OPEN SubscriberCursor;

FETCH NEXT FROM SubscriberCursor INTO @SubscriberID, @SubscriberName, @Balance;

WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT INTO Notifications (SubscriberID, Message)
    VALUES (
        @SubscriberID,
        'Your balance is low. Current balance: ' + CAST(@Balance AS VARCHAR(20))
    );

    SET @CursorCount = @CursorCount + 1;

    FETCH NEXT FROM SubscriberCursor INTO @SubscriberID, @SubscriberName, @Balance;
END;

CLOSE SubscriberCursor;
DEALLOCATE SubscriberCursor;

SET @END_TIME = SYSDATETIME();

SELECT @CursorCount AS NotificationsInserted;
SELECT * FROM Notifications;

PRINT 'CURSOR TIME TAKEN: ' 
    + CAST(DATEDIFF(MICROSECOND, @START_TIME, @END_TIME) AS VARCHAR(20)) 
    + ' MICROSECONDS';
GO

-- ==========================================
-- PART B: USING INSERT ... SELECT (Set-Based)
-- ==========================================
TRUNCATE TABLE Notifications;

DECLARE @START_TIME DATETIME2(7) = SYSDATETIME();
DECLARE @END_TIME DATETIME2(7);

INSERT INTO Notifications (SubscriberID, Message)
SELECT
    SubscriberID,
    'Your balance is low. Current balance: ' + CAST(Balance AS VARCHAR(20))
FROM Subscribers
WHERE Balance < 50;

SET @END_TIME = SYSDATETIME();

SELECT @@ROWCOUNT AS NotificationsInserted;
SELECT * FROM Notifications;

PRINT 'INSERT...SELECT TIME TAKEN: ' 
    + CAST(DATEDIFF(MICROSECOND, @START_TIME, @END_TIME) AS VARCHAR(20)) 
    + ' MICROSECONDS';
GO