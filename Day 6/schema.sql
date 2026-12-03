CREATE DATABASE TelecomDB
--Plans Table
CREATE TABLE plans (
    plan_id INT PRIMARY KEY,
    plan_name VARCHAR(50),
    monthly_fee DECIMAL(10,2),
    data_limit_gb DECIMAL(10,2)
)
--Subscribers Table
CREATE TABLE subscribers (
    sub_id INT PRIMARY KEY,
    sub_name VARCHAR(100),
    circle VARCHAR(50),
    plan_id INT FOREIGN KEY REFERENCES plans(plan_id)
)
--Call Records Table
CREATE TABLE call_records (
    record_id INT PRIMARY KEY,
    sub_id INT FOREIGN KEY REFERENCES subscribers(sub_id),
    call_minutes INT,
    data_used_gb DECIMAL(10,2),
    call_date DATE,
    raw_cdr_text VARCHAR(255) -- Used for Task 2 REGEXP
)
--Invoices Table
CREATE TABLE invoices (
    invoice_id INT PRIMARY KEY,
    sub_id INT FOREIGN KEY REFERENCES subscribers(sub_id),
    bill_month VARCHAR(7), -- Format: YYYY-MM
    amount DECIMAL(10,2),  -- Includes NULLs for Task 4
    due_date DATE,
    status VARCHAR(20)
)
--Sample Seed Data
INSERT INTO plans VALUES
    (1, 'Basic 199', 199.00, 10.0),
    (2, 'Super 499', 499.00, 50.0),
    (3, 'Ultra 999', 999.00, 150.0)

INSERT INTO subscribers VALUES
    (101, 'Karthik Subramanian', 'Chennai', 2),
    (102, 'Karthick Subramani', 'Chennai', 2),  -- Near duplicate for Task 3
    (103, 'Priya Darshini', 'Coimbatore', 1),
    (104, 'Anand Kumar', 'Madurai', 3),
    (105, 'Meena Kumari', 'Chennai', 1)

INSERT INTO call_records VALUES
    (1, 101, 120, 35.5, '2026-10-05', 'CALL_FROM:(044)-2345678 TO:(0422)-9876543 DUR:120m'),
    (2, 101, 80,  20.0, '2026-10-12', 'CALL_FROM:(044)-2345678 TO:(044)-1122334 DUR:80m'),   -- Total 55.5GB > 50GB limit
    (3, 102, 45,  15.0, '2026-10-15', 'CALL_FROM:(044)-8877665 TO:(0452)-4433221 DUR:45m'),
    (4, 103, 200, 14.2, '2026-10-18', 'CALL_FROM:(0422)-5566778 TO:(044)-9988776 DUR:200m'), -- 14.2GB > 10GB limit
    (5, 104, 300, 95.0, '2026-11-02', 'CALL_FROM:(0452)-3344556 TO:(0422)-7788990 DUR:300m')

INSERT INTO invoices VALUES
    (501, 101, '2026-10', 550.00, '2026-10-20', 'UNPAID'), -- Overdue > 15 days
    (502, 102, '2026-10', 499.00, '2026-10-25', 'PAID'),
    (503, 103, '2026-10', 299.00, '2026-10-15', 'UNPAID'), -- Overdue > 15 days
    (504, 104, '2026-11', 999.00, '2026-11-25', 'UNPAID'),
    (505, 105, '2026-11', NULL,   '2026-11-25', 'PENDING')