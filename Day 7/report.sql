
-- ==========================================================
-- TASK 1: Ten Simple Business Queries (Using Clean JOINs)
-- ==========================================================

-- 1.1 Products with return rate > 10%
SELECT p.product_name, SUM(o.qty) AS sold_qty, SUM(ISNULL(r.return_qty, 0)) AS returned_qty
FROM products p
JOIN orders o ON p.product_id = o.product_id
LEFT JOIN returns r ON o.order_id = r.order_id
GROUP BY p.product_name
HAVING (SUM(ISNULL(r.return_qty, 0)) * 100.0 / SUM(o.qty)) > 10

-- 1.2 Customers with returns but NO refund
SELECT DISTINCT c.customer_name, r.return_id
FROM customers c
JOIN orders o ON c.customer_id = o.customer_id
JOIN returns r ON o.order_id = r.order_id
LEFT JOIN refunds rf ON r.return_id = rf.return_id
WHERE rf.refund_id IS NULL

-- 1.3 Stores with highest refund value
SELECT s.store_name, SUM(rf.refund_amount) AS total_refund
FROM stores s
JOIN orders o ON s.store_id = o.store_id
JOIN returns r ON o.order_id = r.order_id
JOIN refunds rf ON r.return_id = rf.return_id
GROUP BY s.store_name
ORDER BY total_refund DESC

-- 1.4 Employees and their Managers (Self Join)
SELECT e.emp_name AS Employee, ISNULL(m.emp_name, 'Top Manager') AS Manager
FROM employees e
LEFT JOIN employees m ON e.manager_id = m.emp_id

-- 1.5 Most common return reasons
SELECT reason, COUNT(*) AS total_returns
FROM returns
GROUP BY reason
ORDER BY total_returns DESC

-- 1.6 Total return count and qty per store
SELECT s.store_name, COUNT(r.return_id) AS return_count, SUM(r.return_qty) AS total_items_returned
FROM stores s
JOIN orders o ON s.store_id = o.store_id
JOIN returns r ON o.order_id = r.order_id
GROUP BY s.store_name

-- 1.7 Average refund amount per category
SELECT c.category_name, AVG(rf.refund_amount) AS avg_refund
FROM categories c
JOIN products p ON c.category_id = p.category_id
JOIN orders o ON p.product_id = o.product_id
JOIN returns r ON o.order_id = r.order_id
JOIN refunds rf ON r.return_id = rf.return_id
GROUP BY c.category_name

-- 1.8 Customers who have NEVER returned anything
SELECT c.customer_name
FROM customers c
JOIN orders o ON c.customer_id = o.customer_id
LEFT JOIN returns r ON o.order_id = r.order_id
GROUP BY c.customer_name
HAVING COUNT(r.return_id) = 0

-- 1.9 Products with zero returns
SELECT p.product_name
FROM products p
LEFT JOIN orders o ON p.product_id = o.product_id
LEFT JOIN returns r ON o.order_id = r.order_id
WHERE r.return_id IS NULL

-- 1.10 Average days taken to issue a refund after return
SELECT AVG(DATEDIFF(DAY, r.return_date, rf.refund_date)) AS avg_refund_days
FROM returns r
JOIN refunds rf ON r.return_id = rf.return_id


-- ==========================================================
-- TASK 2: NULL Pitfall with NOT IN vs NOT EXISTS vs EXCEPT
-- ==========================================================

-- A. WRONG (Returns 0 rows because refunds table has a NULL return_id!)
SELECT return_id FROM returns 
WHERE return_id NOT IN (SELECT return_id FROM refunds)

-- B. FIXED with NOT EXISTS (Safely ignores NULLs -> returns 504)
SELECT r.return_id FROM returns r
WHERE NOT EXISTS (SELECT 1 FROM refunds rf WHERE rf.return_id = r.return_id)

-- C. SAME RESULT with EXCEPT (Set difference -> returns 504)
SELECT return_id FROM returns
EXCEPT
SELECT return_id FROM refunds


-- ==========================================================
-- TASK 3: Top 3 Returned Products per Category (ROW_NUMBER)
-- ==========================================================
WITH ProductRanks AS (
    SELECT 
        c.category_name,
        p.product_name,
        COUNT(r.return_id) AS return_count,
        ROW_NUMBER() OVER (PARTITION BY c.category_name ORDER BY COUNT(r.return_id) DESC) AS rn
    FROM categories c
    JOIN products p ON c.category_id = p.category_id
    LEFT JOIN orders o ON p.product_id = o.product_id
    LEFT JOIN returns r ON o.order_id = r.order_id
    GROUP BY c.category_name, p.product_name
)
SELECT category_name, product_name, return_count
FROM ProductRanks
WHERE rn <= 3


-- ==========================================================
-- TASK 4: Month-on-Month Change (LAG) & GROUPING SETS
-- ==========================================================

-- 4A. Month-on-Month Refund Change using LAG
WITH MonthlyRefunds AS (
    SELECT FORMAT(refund_date, 'yyyy-MM') AS refund_month, SUM(refund_amount) AS total_refund
    FROM refunds
    GROUP BY FORMAT(refund_date, 'yyyy-MM')
)
SELECT 
    refund_month,
    total_refund,
    LAG(total_refund) OVER (ORDER BY refund_month) AS prev_month_refund,
    total_refund - LAG(total_refund) OVER (ORDER BY refund_month) AS mom_change
FROM MonthlyRefunds;

-- 4B. Group Totals using GROUPING SETS (Store-wise, Reason-wise, and Grand Total)
SELECT 
    ISNULL(s.store_name, 'ALL STORES') AS store_name,
    ISNULL(r.reason, 'ALL REASONS') AS reason,
    SUM(rf.refund_amount) AS total_refund
FROM stores s
JOIN orders o ON s.store_id = o.store_id
JOIN returns r ON o.order_id = r.order_id
JOIN refunds rf ON r.return_id = rf.return_id
GROUP BY GROUPING SETS (
    (s.store_name), -- Subtotal per store
    (r.reason),     -- Subtotal per reason
    ()              -- Grand total
);


-- ==========================================================
-- TASK 5: Recursive CTE for Product Category Path
-- ==========================================================
WITH CategoryTree AS (
    -- Anchor: Top-level categories (parent_id IS NULL)
    SELECT category_id, category_name, parent_id, CAST(category_name AS VARCHAR(255)) AS full_path
    FROM categories
    WHERE parent_id IS NULL

    UNION ALL

    -- Recursive: Attach child categories with ' > '
    SELECT c.category_id, c.category_name, c.parent_id, CAST(ct.full_path + ' > ' + c.category_name AS VARCHAR(255))
    FROM categories c
    JOIN CategoryTree ct ON c.parent_id = ct.category_id
)
SELECT p.product_id, p.product_name, ct.full_path
FROM products p
JOIN CategoryTree ct ON p.category_id = ct.category_id;
