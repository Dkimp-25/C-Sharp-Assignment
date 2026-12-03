## PRIMARY KEY
### A PRIMARY KEY uniquely identifies every row in a table.

### Important rules:
- Duplicate values are not allowed.
- NULL values are not allowed.
- A table can have only one PRIMARY KEY constraint.
- SQL Server automatically creates a unique index to enforce the primary key (clustered by default, if no clustered index already exists).

## UNIQUE INDEX
### A UNIQUE INDEX ensures that a particular column or combination of columns does not contain duplicate index keys.

### Unlike a primary key:
- A table can have multiple unique indexes.
- A unique index can allow only one NULL in a single-column unique index.
- It can enforce uniqueness on multiple columns together.

## PRIMARY KEY Vs UNIQUE INDEX
![Alt](diff.png)

## Cost of Over-indexing 
- SQL Server must insert entries into every affected index.
- When indexed columns change, their index entries must be updated.
- SQL Server must remove corresponding entries from indexes.
- Every additional index consumes disk space.
