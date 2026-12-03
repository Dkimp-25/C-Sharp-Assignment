CREATE DATABASE RetailReturnsDB

-- 1. Categories (Self-referencing for Task 5 Recursive CTE)
CREATE TABLE categories (
    category_id INT PRIMARY KEY,
    category_name VARCHAR(50),
    parent_id INT NULL -- NULL means Top-Level Category
)

-- 2. Products
CREATE TABLE products (
    product_id INT PRIMARY KEY,
    product_name VARCHAR(100),
    category_id INT FOREIGN KEY REFERENCES categories(category_id),
    price DECIMAL(10,2)
)

-- 3. Customers & Stores
CREATE TABLE customers (
    customer_id INT PRIMARY KEY,
    customer_name VARCHAR(100),
    city VARCHAR(50)
)

CREATE TABLE stores (
    store_id INT PRIMARY KEY,
    store_name VARCHAR(100),
    city VARCHAR(50)
)

-- 4. Employees (Self-referencing for Manager in Task 1)
CREATE TABLE employees (
    emp_id INT PRIMARY KEY,
    emp_name VARCHAR(100),
    manager_id INT NULL,
    store_id INT FOREIGN KEY REFERENCES stores(store_id)
)

-- 5. Orders, Returns, Refunds
CREATE TABLE orders (
    order_id INT PRIMARY KEY,
    customer_id INT FOREIGN KEY REFERENCES customers(customer_id),
    product_id INT FOREIGN KEY REFERENCES products(product_id),
    store_id INT FOREIGN KEY REFERENCES stores(store_id),
    order_date DATE,
    qty INT
)

CREATE TABLE returns (
    return_id INT PRIMARY KEY,
    order_id INT FOREIGN KEY REFERENCES orders(order_id),
    return_date DATE,
    reason VARCHAR(100),
    return_qty INT
)

CREATE TABLE refunds (
    refund_id INT PRIMARY KEY,
    return_id INT NULL, -- Includes NULL for Task 2 pitfall demo!
    refund_amount DECIMAL(10,2),
    refund_date DATE
)


-- Sample Seed Data
INSERT INTO categories VALUES 
    (1, 'Electronics', NULL), (2, 'Mobiles', 1), (3, 'Smartphones', 2),
    (4, 'Fashion', NULL), (5, 'Footwear', 4)

INSERT INTO products VALUES 
    (101, 'iPhone 16', 3, 80000), (102, 'Galaxy S25', 3, 70000),
    (103, 'Running Shoes', 5, 3000), (104, 'Casual Sneakers', 5, 2500)

INSERT INTO customers VALUES (1, 'Arun', 'Chennai'), (2, 'Divya', 'Coimbatore'), (3, 'Kiran', 'Madurai')
INSERT INTO stores VALUES (10, 'Chennai Central', 'Chennai'), (20, 'Kovai Mall', 'Coimbatore')
INSERT INTO employees VALUES (1, 'Ramesh (Mgr)', NULL, 10), (2, 'Suresh', 1, 10), (3, 'Priya', 1, 20)

INSERT INTO orders VALUES 
    (1001, 1, 101, 10, '2026-09-10', 10), (1002, 2, 102, 10, '2026-09-15', 5),
    (1003, 1, 103, 20, '2026-10-05', 20), (1004, 3, 104, 20, '2026-10-12', 10)

INSERT INTO returns VALUES 
    (501, 1001, '2026-09-18', 'Defective', 2),  -- 2/10 = 20% return rate (>10%)
    (502, 1002, '2026-09-20', 'Wrong Color', 1),-- 1/5 = 20% return rate (>10%)
    (503, 1003, '2026-10-10', 'Size Issue', 1), -- 1/20 = 5% return rate
    (504, 1004, '2026-10-18', 'Damaged', 2)    -- 2/10 = 20% (No refund yet!)

INSERT INTO refunds VALUES 
    (901, 501, 160000, '2026-09-20'),
    (902, 502, 70000, '2026-09-22'),
    (903, 503, 3000, '2026-10-12'),
    (904, NULL, 500, '2026-10-15') -- NULL return_id for Task 2!


select * from returns
select * from stores
select * from categories
select * from products
select * from orders
select * from refunds






