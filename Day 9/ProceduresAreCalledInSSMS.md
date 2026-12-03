## To call a stored procedure from SQL Server Management Studio (SSMS)
### Basic Syntax to call Procedure
``` sql
    EXEC ProcedureName;
```
#### (OR)
``` sql
    EXECUTE ProcedureName;
```

### Procedure Without Parameters

``` sql
CREATE PROCEDURE GetAllEmployees
AS
BEGIN
    SELECT * FROM Employees;
END;
```

#### Calling Procedures
``` sql
EXEC GetAllEmployees;
```

### Procedure With Parameters

``` sql
CREATE PROCEDURE GetEmployeeByID
    @ID INT
AS
BEGIN
    SELECT *
    FROM Employees
    WHERE EmployeeID = @ID;
END;
```

#### Calling Procedures
``` sql
EXEC GetEmployeeByID @ID = 101;
```

#### (Or)
``` sql
EXEC GetEmployeeByID 101;
```

### How to execute in SSMS
1. Open SSMS.
2. Select your database.
3. Click New Query.
4. Type the EXEC statement along with Stored Procedure Name.
5. Click Execute or press F5.
6. View the result in the Results tab.
