# Set 3 – Hospital Patient Records: Database Normalisation (1NF to 3NF)

## Overview of the Problem (Unnormalized Flat Sheet – UNF)
Initially, the hospital stores all patient visit records in a single flat sheet with the following structure:
`(PatientName, Address, DoctorName, DepartmentName, VisitDate, Diagnosis, Prescription, BillAmount)`

### Sample Unnormalized Data (UNF)
| PatientName | Address | DoctorName | DepartmentName | VisitDate | Diagnosis | Prescription | BillAmount |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Ramesh Babu | 12 Anna Nagar, Chennai | Dr. Arun Kumar | Cardiology | 2026-11-10 | Hypertension | Amlodipine 5mg, Aspirin 75mg | 1500.00 |
| Meena Sundaram | 45 Gandhi Puram, Kovai | Dr. Priya Nair | Orthopedics | 2026-11-11 | Knee Sprain | Ibuprofen 400mg | 850.00 |
| Ramesh Babu | 12 Anna Nagar, Chennai | Dr. Arun Kumar | Cardiology | 2026-11-15 | Routine Checkup | Amlodipine 5mg | 1000.00 |

### Anomalies in the Flat Sheet
* **Insertion Anomaly:** Cannot add a new doctor or department to the system until a patient actually visits them.
* **Update Anomaly:** If `Ramesh Babu` changes his address or `Dr. Arun Kumar` moves to a different department, multiple rows must be updated; missing one causes data inconsistency.
* **Deletion Anomaly:** If `Meena Sundaram`'s single visit record is deleted, we completely lose her contact address and `Dr. Priya Nair`'s department details.

---

## Step 1: First Normal Form (1NF)

### Rules Applied
1. Eliminate repeating groups and multi-valued attributes (ensure **atomicity** in every cell).
2. Assign a unique **Primary Key (`VisitID`)** to uniquely identify each visit record.

### Transformation
* Added `VisitID` as the Primary Key.
* Split multi-valued prescriptions (e.g., `Amlodipine 5mg, Aspirin 75mg`) into atomic rows or structured line items so each cell holds a single indivisible value.

### 1NF Table Representation
| VisitID (PK) | PatientID | PatientName | Address | DoctorID | DoctorName | DepartmentName | VisitDate | Diagnosis | Prescription | BillAmount |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1001 | P01 | Ramesh Babu | 12 Anna Nagar, Chennai | D01 | Dr. Arun Kumar | Cardiology | 2026-11-10 | Hypertension | Amlodipine 5mg | 1500.00 |
| 1002 | P02 | Meena Sundaram | 45 Gandhi Puram, Kovai | D02 | Dr. Priya Nair | Orthopedics | 2026-11-11 | Knee Sprain | Ibuprofen 400mg | 850.00 |
| 1003 | P01 | Ramesh Babu | 12 Anna Nagar, Chennai | D01 | Dr. Arun Kumar | Cardiology | 2026-11-15 | Routine Checkup | Amlodipine 5mg | 1000.00 |

---

## Step 2: Second Normal Form (2NF)

### Rules Applied
1. The schema must already be in **1NF**.
2. Eliminate **Partial Dependencies** (every non-key attribute must depend on the entire Primary Key, not just part of a composite key or an embedded entity key).

### Decomposition Analysis
In the 1NF table, patient details (`PatientName`, `Address`) depend only on `PatientID`, and doctor details (`DoctorName`, `DepartmentName`) depend only on `DoctorID`—neither depends on `VisitID`. Therefore, we decompose them into separate master tables.

#### 1. `Patients` Table (Extracted Patient Attributes)
* **Functional Dependency:** `PatientID -> {PatientName, Address, Phone}`

| PatientID (PK) | PatientName | Address | Phone |
| :--- | :--- | :--- | :--- |
| 1 | Ramesh Babu | 12 Anna Nagar, Chennai | 9876543210 |
| 2 | Meena Sundaram | 45 Gandhi Puram, Kovai | 9876543211 |

#### 2. `Doctors` Table (Extracted Doctor Attributes)
* **Functional Dependency:** `DoctorID -> {DoctorName, Specialization, DepartmentName}`

| DoctorID (PK) | DoctorName | Specialization | DepartmentName |
| :--- | :--- | :--- | :--- |
| 1 | Dr. Arun Kumar | Cardiologist | Cardiology |
| 2 | Dr. Priya Nair | Orthopedic Surgeon | Orthopedics |

#### 3. `Visits` Table (Remaining Visit & Billing Attributes)
| VisitID (PK) | PatientID (FK) | DoctorID (FK) | VisitDate | Diagnosis | Prescription | BillAmount |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1001 | 1 | 1 | 2026-11-10 | Hypertension | Amlodipine 5mg | 1500.00 |
| 1002 | 2 | 2 | 2026-11-11 | Knee Sprain | Ibuprofen 400mg | 850.00 |
| 1003 | 1 | 1 | 2026-11-15 | Routine Checkup | Amlodipine 5mg | 1000.00 |

---

## Step 3: Third Normal Form (3NF)

### Rules Applied
1. The schema must already be in **2NF**.
2. Eliminate **Transitive Dependencies** (non-key attributes must not depend on other non-key attributes).
3. Separate distinct business domains (Clinical Visit vs. Financial Billing) to prevent nullable attributes and update anomalies.

### Decomposition Analysis
1. **Resolving `DoctorID -> DepartmentID -> DepartmentName`:** In the 2NF `Doctors` table, `DepartmentName` and `FloorNumber` describe the department, not the doctor (`DoctorID -> DepartmentID -> {DepartmentName, FloorNumber}`). We extract `Departments` into its own table.
2. **Separating `Billing` from `Visits`:** Financial attributes (`BillAmount`, `PaymentStatus`, `BillDate`) belong to the billing lifecycle rather than clinical consultation. Separating `Billing` ensures a visit can be logged (`Status = 'OPEN'`) before a bill is generated without leaving `NULL` billing columns in `Visits`.

### Final 3NF Tables (5 Normalized Entities)

#### Table 1: `Departments`
| DepartmentID (PK) | DepartmentName | FloorNumber |
| :--- | :--- | :--- |
| 1 | Cardiology | 2 |
| 2 | Orthopedics | 3 |

#### Table 2: `Doctors`
| DoctorID (PK) | DoctorName | Specialization | DepartmentID (FK) |
| :--- | :--- | :--- | :--- |
| 1 | Dr. Arun Kumar | Cardiologist | 1 |
| 2 | Dr. Priya Nair | Orthopedic Surgeon | 2 |

#### Table 3: `Patients`
| PatientID (PK) | PatientName | Address | Phone |
| :--- | :--- | :--- | :--- |
| 1 | Ramesh Babu | 12 Anna Nagar, Chennai | 9876543210 |
| 2 | Meena Sundaram | 45 Gandhi Puram, Kovai | 9876543211 |

#### Table 4: `Visits`
| VisitID (PK) | PatientID (FK) | DoctorID (FK) | VisitDate | Diagnosis | Prescription | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1001 | 1 | 1 | 2026-11-10 | Hypertension | Amlodipine 5mg | CLOSED |
| 1002 | 2 | 2 | 2026-11-11 | Knee Sprain | Ibuprofen 400mg | OPEN |
| 1003 | 1 | 1 | 2026-11-15 | Routine Checkup | Amlodipine 5mg | OPEN |

#### Table 5: `Billing`
| BillID (PK) | VisitID (FK, UNIQUE) | BillAmount | PaymentStatus | BillDate |
| :--- | :--- | :--- | :--- | :--- |
| 1 | 1001 | 1500.00 | PAID | 2026-11-10 |
| 2 | 1002 | 850.00 | PENDING | 2026-11-11 |

---

## Summary of Normalisation Progression

| Normal Form | Key Action Taken | Tables Resulting | Anomalies Eliminated |
| :--- | :--- | :--- | :--- |
| **UNF** | Single flat spreadsheet with repeating values | 1 Flat Table | None (All anomalies present) |
| **1NF** | Assigned `VisitID` PK; enforced atomic cell values | `HospitalVisits_1NF` | Eliminated repeating groups |
| **2NF** | Removed partial dependencies on Patient & Doctor | `Patients`, `Doctors`, `Visits` | Eliminated redundant patient/doctor storage |
| **3NF** | Removed transitive dependency (`Department`) & separated `Billing` | `Departments`, `Doctors`, `Patients`, `Visits`, `Billing` | Eliminated all Insertion, Update, and Deletion anomalies |

## Task 5: Denormalisation Strategy & Trade-offs

While **3NF (Third Normal Form)** eliminates data redundancy and protects data integrity during transactional writes (OLTP), querying across 5 normalized tables (`Departments`, `Doctors`, `Patients`, `Visits`, `Billing`) requires multiple `JOIN` operations. In high-traffic hospital scenarios, selective **denormalisation** improves read performance at the cost of extra storage and write complexity.

### When to Denormalise & Associated Trade-offs

| Scenario (When to Denormalise) | Schema Modification in Hospital Model | Performance Benefit | Trade-off / Risk Involved |
| :--- | :--- | :--- | :--- |
| **1. High-Frequency Bill & Receipt Generation** | Duplicate `PatientName`, `DoctorName`, and `DepartmentName` directly inside the `Billing` table. | Eliminates 4-way `JOIN` queries during checkout/discharge; receipts load via a fast single-row lookup. | **Update Anomaly & Data Staleness:** If a doctor transfers departments or a patient updates their name, historical bills either retain stale names or require expensive multi-row updates. |
| **2. Executive Dashboards & Daily Revenue Analytics** | Create a pre-aggregated `DailyDepartmentSummary` table storing `TotalVisits` and `TotalRevenue` per department per day. | Avoids running real-time `SUM()` and `COUNT()` aggregations over millions of historical `Visits` and `Billing` rows. | **Write Overhead & Sync Latency:** Every new visit or bill requires a trigger or batch job to update the summary table, slightly slowing down write operations. |
| **3. Historical Audit & Legal Compliance** | Store point-in-time snapshots of `PatientAddress` and `DepartmentName` inside the `Visits` table at the time of consultation. | Preserves exact historical accuracy (e.g., proving which department a doctor belonged to on a past visit date) without complex temporal tables. | **Increased Storage Footprint:** Repeating text strings (`Address`, `DepartmentName`) across every visit row increases disk and memory usage. |
| **4. Reception Desk Patient Search & Lookup** | Add derived columns `TotalVisitsCount` and `LastVisitDate` directly to the `Patients` table. | Instant lookup at the front desk without executing expensive `MAX(VisitDate)` or `COUNT(*)` subqueries on `Visits`. | **Complex Application Logic:** Deleting or cancelling a visit requires custom triggers/logic to recalculate and resynchronize counts and dates, increasing bug risk. |

### Key Takeaway
* **Keep 3NF** for core transactional workflows (registering patients, logging visits, updating diagnoses) where **data accuracy** is critical.
* **Apply Denormalisation** selectively for read-heavy reporting, billing receipts, and historical snapshots where **query speed** outweighs storage costs.