-- ==========================================================
-- TASK 1: Eight Business Reporting Queries
-- ==========================================================

-- 1.1 Total call minutes per plan
SELECT p.plan_name, ISNULL(SUM(c.call_minutes), 0) AS total_minutes
FROM plans p
LEFT JOIN subscribers s ON p.plan_id = s.plan_id
LEFT JOIN call_records c ON s.sub_id = c.sub_id
GROUP BY p.plan_name

-- 1.2 Subscribers exceeding their data limit
SELECT s.sub_id, s.sub_name, p.data_limit_gb, SUM(c.data_used_gb) AS total_used_gb
FROM subscribers s
JOIN plans p ON s.plan_id = p.plan_id
JOIN call_records c ON s.sub_id = c.sub_id
GROUP BY s.sub_id, s.sub_name, p.data_limit_gb
HAVING SUM(c.data_used_gb) > p.data_limit_gb

-- 1.3 Month-wise revenue
SELECT bill_month, SUM(ISNULL(amount, 0)) AS monthly_revenue
FROM invoices
GROUP BY bill_month
ORDER BY bill_month

-- 1.4 Invoices overdue by more than 15 days
SELECT invoice_id, sub_id, amount, due_date, DATEDIFF(DAY, due_date, GETDATE()) AS days_overdue
FROM invoices
WHERE status = 'UNPAID' AND DATEDIFF(DAY, due_date, GETDATE()) > 15

-- 1.5 Subscribers with no usage
SELECT s.sub_id, s.sub_name, s.circle
FROM subscribers s
LEFT JOIN call_records c ON s.sub_id = c.sub_id
WHERE c.record_id IS NULL

-- 1.6 ARPU (Average Revenue Per User) by circle
SELECT s.circle, 
       CAST(SUM(ISNULL(i.amount, 0)) / COUNT(DISTINCT s.sub_id) AS DECIMAL(10,2)) AS ARPU
FROM subscribers s
LEFT JOIN invoices i ON s.sub_id = i.sub_id
GROUP BY s.circle

-- 1.7 Plan popularity (Subscriber count per plan)
SELECT p.plan_name, COUNT(s.sub_id) AS subscriber_count
FROM plans p
LEFT JOIN subscribers s ON p.plan_id = s.plan_id
GROUP BY p.plan_name
ORDER BY subscriber_count DESC

-- 1.8 Top-10 data consumers
SELECT TOP 10 s.sub_id, s.sub_name, ISNULL(SUM(c.data_used_gb), 0) AS total_data_gb
FROM subscribers s
LEFT JOIN call_records c ON s.sub_id = c.sub_id
GROUP BY s.sub_id, s.sub_name
ORDER BY total_data_gb DESC


-- ==========================================================
-- TASK 2: REGEXP_SUBSTR & REGEXP_COUNT on Raw Call-Detail Text
-- ==========================================================
-- Extracts first area code in brackets e.g., (044) and counts total area codes per record
SELECT 
    record_id,
    raw_cdr_text,
    REGEXP_SUBSTR(raw_cdr_text, '\([0-9]{3,4}\)') AS caller_area_code,
    REGEXP_COUNT(raw_cdr_text, '\([0-9]{3,4}\)') AS total_area_codes_found
FROM call_records


-- ==========================================================
-- TASK 3: Fuzzy String Matching for Duplicate Subscribers
-- ==========================================================
-- Uses SOUNDEX & DIFFERENCE (0 to 4 scale; >= 3 indicates high phonetic similarity)
SELECT 
    a.sub_id AS id_1, a.sub_name AS name_1,
    b.sub_id AS id_2, b.sub_name AS name_2,
    DIFFERENCE(a.sub_name, b.sub_name) AS similarity_score
FROM subscribers a
JOIN subscribers b ON a.sub_id < b.sub_id
WHERE DIFFERENCE(a.sub_name, b.sub_name) >= 3


-- ==========================================================
-- TASK 4: Effect of NULL on SUM & AVG + Fix with ISNULL/COALESCE
-- ==========================================================
SELECT 
    SUM(amount) AS raw_sum,                          -- Ignores NULL
    AVG(amount) AS raw_avg_wrong,                    -- Divides by 4 instead of 5 (Skewed!)
    AVG(ISNULL(amount, 0)) AS corrected_avg_isnull,  -- Treats NULL as 0, divides by 5
    AVG(COALESCE(amount, 0)) AS corrected_avg_coalesce
FROM invoices


-- ==========================================================
-- TASK 5: Revenue per Plan and Circle (JOIN + GROUP BY + Aggregate)
-- ==========================================================
SELECT 
    p.plan_name,
    s.circle,
    COUNT(DISTINCT s.sub_id) AS total_subscribers,
    SUM(ISNULL(i.amount, 0)) AS total_revenue
FROM subscribers s
JOIN plans p ON s.plan_id = p.plan_id
LEFT JOIN invoices i ON s.sub_id = i.sub_id
GROUP BY p.plan_name, s.circle
ORDER BY p.plan_name, total_revenue DESC
