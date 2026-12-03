USE master;

Drop database DEMO;

create database DEMO;

use DEMO;

CREATE TABLE Products
(
    ProductID INT PRIMARY KEY,
    ProductName VARCHAR(100) NOT NULL,
    Category VARCHAR(50),
    Price DECIMAL(10,2),
    Stock INT NOT NULL CHECK (Stock >= 0)
);
CREATE TABLE Orders
(
    OrderID INT PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2),
    OrderStatus VARCHAR(20) DEFAULT 'Pending'
);
CREATE TABLE OrderLines
(
    OrderLineID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2),

    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
INSERT INTO Products
(ProductID, ProductName, Category, Price, Stock)
VALUES
(101, 'Laptop', 'Electronics', 50000, 10),
(102, 'Mouse', 'Electronics', 500, 50),
(103, 'Keyboard', 'Electronics', 1000, 30),
(104, 'Chair', 'Furniture', 5000, 15),
(105, 'Table', 'Furniture', 8000, 5);

SELECT * FROM Products;
SELECT * FROM Orders;
SELECT * FROM OrderLines;

-- Task1.
BEGIN TRY

    BEGIN TRANSACTION;

    -- Step 1: Decrease laptop stock
    UPDATE Products
    SET Stock = Stock - 2
    WHERE ProductID = 101
      AND Stock >= 2;

    IF @@ROWCOUNT = 0
        THROW 50001, 'Laptop stock insufficient', 1;


    -- Step 2: Decrease mouse stock
    UPDATE Products
    SET Stock = Stock - 3
    WHERE ProductID = 102
      AND Stock >= 50;

    IF @@ROWCOUNT = 0
        THROW 50002, 'Mouse stock insufficient', 1;


    -- Step 3: Insert order
    INSERT INTO Orders
    (OrderID, CustomerID, TotalAmount, OrderStatus)
    VALUES
    (1001, 1, 101500, 'Pending');


    -- Step 4: Insert order lines
    INSERT INTO OrderLines
    (OrderID, ProductID, Quantity, UnitPrice)
    VALUES
    (1001, 101, 2, 50000),
    (1001, 102, 3, 500);


    -- Step 5: Commit
    COMMIT TRANSACTION;

    PRINT 'Order placed successfully';

END TRY

BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT 'Transaction failed';
    PRINT ERROR_MESSAGE();

END CATCH;

SELECT * FROM Products;

SELECT * FROM Orders

SELECT * FROM OrderLines

-- Task 2.


BEGIN TRANSACTION;

DECLARE @Stock INT;

SELECT @Stock = Stock
FROM Products
WHERE ProductID = 103;

WAITFOR DELAY '00:00:10';

UPDATE Products
SET Stock = @Stock - 1
WHERE ProductID = 103;

COMMIT TRANSACTION;


--- Using Serializable

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

BEGIN TRANSACTION;

DECLARE @Stock INT;

SELECT @Stock = Stock
FROM Products
WHERE ProductID = 103;

WAITFOR DELAY '00:00:10';

UPDATE Products
SET Stock = @Stock - 1
WHERE ProductID = 103;

COMMIT TRANSACTION;

-- Task 3.

SET STATISTICS IO ON
-- Customer-wise order report
SELECT
    OrderID,
    CustomerID,
    OrderDate,
    TotalAmount,
    OrderStatus
FROM Orders
WHERE CustomerID = 1;

CREATE NONCLUSTERED INDEX IX_Orders_CustomerID
ON Orders(CustomerID);

SELECT
    OrderID,
    CustomerID,
    OrderDate,
    TotalAmount,
    OrderStatus
FROM Orders
WHERE CustomerID = 1;

-- Stock-by-category report
SELECT
    Category,
    ProductName,
    Stock
FROM Products
WHERE Category = 'Electronics';

CREATE NONCLUSTERED INDEX IX_Products_Category
ON Products(Category)
INCLUDE (ProductName, Stock);

SELECT
    Category,
    ProductName,
    Stock
FROM Products
WHERE Category = 'Electronics';

-- Task 4.

use DEMO;
CREATE TABLE A
(
    ProductID INT PRIMARY KEY,
    ProductName VARCHAR(100),
    Category VARCHAR(50),
    Price DECIMAL(10,2),
    Stock INT,
    SupplierID INT
);

CREATE TABLE B
(
    ProductID INT PRIMARY KEY,
    ProductName VARCHAR(100),
    Category VARCHAR(50),
    Price DECIMAL(10,2),
    Stock INT,
    SupplierID INT
);
-- Over Indexing
CREATE INDEX IX_ProductName
ON B(ProductName);

CREATE INDEX IX_Category
ON Products_OverIndexed(Category);

CREATE INDEX IX_Price
ON B(Price);

CREATE INDEX IX_Stock
ON B(Stock);

insert into A Values (51, 'Television', 'Electronics', 40000, 5, 101)

insert into B Values (51, 'Television', 'Electronics', 40000, 5, 101)






