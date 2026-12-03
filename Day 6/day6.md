# Set 3 – Telecom Usage and Billing: Output & Analysis Report

## Overview
This report documents the SQL query outputs, regex extraction logic, fuzzy duplicate detection thresholds, NULL handling behavior, and multi-dimensional revenue summaries generated from the `TelecomDB` database (`plans`, `subscribers`, `call_records`, and `invoices`).

---

## Task 1: Eight Business Reporting Queries & Outputs

### 1.1 Total Call Minutes per Plan
Calculates cumulative voice usage across each subscription tier using `LEFT JOIN` so plans with zero usage still appear.

| plan_name | total_minutes |
| :--- | :--- |
| Basic 199 | 200 |
| Super 499 | 245 |
| Ultra 999 | 300 |

---

### 1.2 Subscribers Exceeding Their Data Limit
Identifies subscribers whose total data consumption (`SUM(data_used_gb)`) exceeds their subscribed plan's quota (`data_limit_gb`).

| sub_id | sub_name | data_limit_gb | total_used_gb |
| :--- | :--- | :--- | :--- |
| 101 | Karthik Subramanian | 50.00 | 55.50 |
| 103 | Priya Darshini | 10.00 | 14.20 |

---

### 1.3 Month-Wise Revenue
Aggregates billed revenue per billing cycle (`YYYY-MM`) while safely coalescing `NULL` invoice amounts to `0`.

| bill_month | monthly_revenue |
| :--- | :--- |
| 2026-10 | 1348.00 |
| 2026-11 | 999.00 |

---

### 1.4 Invoices Overdue by More Than 15 Days
Filters `UNPAID` invoices where the elapsed duration between `due_date` and the current date (`2026-11-18`) exceeds 15 days.

| invoice_id | sub_id | amount | due_date | days_overdue |
| :--- | :--- | :--- | :--- | :--- |
| 501 | 101 | 550.00 | 2026-10-20 | 29 |
| 503 | 103 | 299.00 | 2026-10-15 | 34 |

---

### 1.5 Subscribers with No Usage
Uses a `LEFT JOIN` anti-pattern (`WHERE c.record_id IS NULL`) to locate inactive subscribers who have zero call or data records.

| sub_id | sub_name | circle |
| :--- | :--- | :--- |
| 105 | Meena Kumari | Chennai |

---

### 1.6 ARPU (Average Revenue Per User) by Circle
Computes Average Revenue Per User per telecom circle by dividing total circle revenue by distinct active subscribers in that circle (including zero-revenue users).

| circle | ARPU |
| :--- | :--- |
| Chennai | 349.67 |
| Coimbatore | 299.00 |
| Madurai | 999.00 |

---

### 1.7 Plan Popularity
Ranks plans based on total enrolled subscribers.

| plan_name | subscriber_count |
| :--- | :--- |
| Basic 199 | 2 |
| Super 499 | 2 |
| Ultra 999 | 1 |

---

### 1.8 Top-10 Data Consumers
Ranks subscribers in descending order of total data consumed (`GB`).

| sub_id | sub_name | total_data_gb |
| :--- | :--- | :--- |
| 104 | Anand Kumar | 95.00 |
| 101 | Karthik Subramanian | 55.50 |
| 102 | Karthick Subramani | 15.00 |
| 103 | Priya Darshini | 14.20 |
| 105 | Meena Kumari | 0.00 |

---

## Task 2: Area Code Extraction & Count (`REGEXP_SUBSTR` & `REGEXP_COUNT`)

Using the regex pattern `\([0-9]{3,4}\)`, `REGEXP_SUBSTR` extracts the originating STD/area code from the raw CDR string, while `REGEXP_COUNT` counts total area code occurrences (both caller and receiver) per call record.

| record_id | raw_cdr_text | caller_area_code | total_area_codes_found |
| :--- | :--- | :--- | :--- |
| 1 | `CALL_FROM:(044)-2345678 TO:(0422)-9876543 DUR:120m` | `(044)` | 2 |
| 2 | `CALL_FROM:(044)-2345678 TO:(044)-1122334 DUR:80m` | `(044)` | 2 |
| 3 | `CALL_FROM:(044)-8877665 TO:(0452)-4433221 DUR:45m` | `(044)` | 2 |
| 4 | `CALL_FROM:(0422)-5566778 TO:(044)-9988776 DUR:200m` | `(0422)` | 2 |
| 5 | `CALL_FROM:(0452)-3344556 TO:(0422)-7788990 DUR:300m` | `(0452)` | 2 |

---

## Task 3: Fuzzy String Matching for Duplicate Subscribers

### Query Output
| id_1 | name_1 | id_2 | name_2 | similarity_score |
| :--- | :--- | :--- | :--- | :--- |
| 101 | Karthik Subramanian | 102 | Karthick Subramani | 4 |

### Explanation of Threshold Chosen (`DIFFERENCE >= 3`)
* **How it Works:** SQL Server's `DIFFERENCE()` function compares the 4-character phonetic `SOUNDEX` encodings of two strings and returns an integer score between **0** (no phonetic similarity) and **4** (strongest phonetic match).
* **Why `>= 3` was Chosen:**
  * **Captures Spelling Variations:** Minor spelling differences or truncated suffixes (e.g., *"Karthik Subramanian"* vs. *"Karthick Subramani"*) share identical phonetic roots and score **3 or 4**, accurately flagging likely duplicate customer profiles.
  * **Prevents False Positives:** Setting the threshold lower (`1` or `2`) would falsely flag unrelated subscriber names that merely share a single starting consonant or vowel sound.

---

## Task 4: Effect of `NULL` on `SUM` and `AVG`

### Comparison Output
| raw_sum | raw_avg_wrong | corrected_avg_isnull | corrected_avg_coalesce |
| :--- | :--- | :--- | :--- |
| 2347.00 | 586.75 | 469.40 | 469.40 |

### Analysis & Explanation
1. **Effect on `SUM(amount)`:** SQL aggregate functions ignore `NULL` values during addition (`550 + 499 + 299 + 999 = 2347.00`). Thus, `SUM` remains unaffected mathematically, though `COALESCE(SUM(amount), 0)` is best practice if all rows in a group are `NULL`.
2. **Effect on `AVG(amount)`:** Because `AVG` ignores `NULL` entries in both the numerator and denominator, SQL Server divides `2347.00` by **4** valid invoices instead of **5** total invoices (`2347.00 / 4 = 586.75`), artificially inflating the average bill value.
3. **Correction with `ISNULL` / `COALESCE`:** Wrapping the column in `ISNULL(amount, 0)` or `COALESCE(amount, 0)` converts the `NULL` invoice (`invoice_id = 505`) into `0.00`, forcing `AVG` to divide across all 5 invoices (`2347.00 / 5 = 469.40`).

---

## Task 5: Revenue Breakdown by Plan and Circle (`JOIN` + `GROUP BY`)

Combines `subscribers`, `plans`, and `invoices` to evaluate regional plan performance.

| plan_name | circle | total_subscribers | total_revenue |
| :--- | :--- | :--- | :--- |
| Basic 199 | Coimbatore | 1 | 299.00 |
| Basic 199 | Chennai | 1 | 0.00 |
| Super 499 | Chennai | 2 | 1049.00 |
| Ultra 999 | Madurai | 1 | 999.00 |