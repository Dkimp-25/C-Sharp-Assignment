# Set 3 - Healthcare Reporting Modernisation

## Project run commands

Run these commands from the HealthcareReporting project directory in PowerShell:

```powershell
dotnet build ".\Day 17 HealthcareReporting.csproj"
dotnet run --project ".\Day 17 HealthcareReporting.csproj"
```

`Program.cs` remains the main entry point. The sample `patients.csv` is copied into the build output under `FileBasedReport`, and the default path is resolved from `AppContext.BaseDirectory`. This avoids depending on Visual Studio's working directory (which is normally `bin\Debug\net10.0`). Pass a different CSV path as an argument to override the sample.

## Task 1 - C# 14 reporting refactor

The project targets .NET 10 and C# 14. Its reporting module demonstrates the `field` keyword in validated `Patient` properties, extension members for report helpers, collection expressions for target-typed collections, and a partial constructor implemented across service partial files. The adoption table appears below and is also printed by `Program.cs`.

## Task 2 - File-based healthcare CSV app

The assessment uses the requested files `FileBasedReport\HealthcareCsvApp.cs` and `FileBasedReport\patients.csv`. Run the file-based app from the project directory:

```powershell
dotnet run --file ".\FileBasedReport\HealthcareCsvApp.cs" -- ".\FileBasedReport\patients.csv"
```

The program prints record count, average age, department counts, and senior patients. It requires the exact four-column header/order (`PatientId,Name,Age,Department`), a simple comma-separated row with four fields, positive integer IDs, a nonblank name/department, and age 0-120. It uses `Split(',')`, loads the entire CSV into memory, and therefore does not support quoted commas, escaped quotes, or multiline fields. It is an educational example, not a production healthcare import system. Bad rows are rejected rather than silently skipped.

## Task 3 - Convert the file-based app into a project

### Before conversion

```text
HealthcareReporting/
  FileBasedReport/
    HealthcareCsvApp.cs
    patients.csv
```

From the `HealthcareReporting` directory, convert the named file:

```powershell
dotnet project convert ".\FileBasedReport\HealthcareCsvApp.cs" --output ".\ConvertedHealthcareCsvApp"
```

The .NET SDK generated `ConvertedHealthcareCsvApp\HealthcareCsvApp.cs` and `ConvertedHealthcareCsvApp\HealthcareCsvApp.csproj`. The source is carried into the project; the project file supplies executable output, target framework, language version, nullable and implicit-using settings. The original CSV remains a separate input file. For this assignment, the generated project file is set to `net10.0` and C# 14; SDK-added AOT and tool-packaging settings were removed because they are unnecessary for this console demonstration.

### After conversion

```text
HealthcareReporting/
  FileBasedReport/
    HealthcareCsvApp.cs       (standalone source)
    patients.csv              (input data)
  ConvertedHealthcareCsvApp/
    HealthcareCsvApp.cs       (converted project source)
    HealthcareCsvApp.csproj   (project configuration)
```

Build and run the converted project from the parent directory, passing the CSV path explicitly:

```powershell
dotnet build ".\ConvertedHealthcareCsvApp\HealthcareCsvApp.csproj"
dotnet run --project ".\ConvertedHealthcareCsvApp\HealthcareCsvApp.csproj" -- ".\FileBasedReport\patients.csv"
```

Conversion provides normal project configuration, repeatable build/run commands, easier IDE and test integration, and a place to manage project references and packages. It does not automatically make CSV parsing more capable or copy the data file into every output directory; keep supplying the path or explicitly configure content copying.

## Task 4 - AI refactoring suggestion and review

To create an AI-generated suggestion, provide the AI with `Program.cs`, `Models\Patient.cs`, and the service files. Ask: *"Suggest small .NET 10/C# 14 refactors for readability and maintainability. Preserve patient and CSV validation, avoid unnecessary dependencies, and explain performance and healthcare-data reliability trade-offs. Do not edit the files; return a numbered suggestion list."* Review each recommendation against behavior and data integrity before adopting it.

The following realistic suggestion is reviewed in this assessment:

> Use collection expressions where target types are clear; keep or strengthen validation for patient names, ages, IDs, CSV headers, and malformed rows; keep report-only helpers outside the Patient model; replace throwing CSV number conversions with TryParse; avoid adding a CSV package for the fixed training format; merge the partial constructor into a normal constructor for a small service.

| Change | Decision | Reason |
|---|---|---|
| Use collection expressions for target-typed patient and age collections. | ACCEPT | Improves readability and avoids redundant construction syntax without changing the resulting values. |
| Replace validated `Name` and `Age` properties with unrestricted auto-properties. | REJECT | Blank names and out-of-range ages could enter reports. Model invariants are more important than a small reduction in code. |
| Validate CSV headers, field count, patient ID, name, age, and department; use `TryParse`. | ACCEPT | Invalid records are clearly rejected, avoiding unhandled parse exceptions and unreliable summaries. This improves data reliability. |
| Keep senior-status and description behavior in extension members. | ACCEPT | Keeps presentation helpers out of the domain model and retains clear instance-style call sites. |
| Add a third-party CSV package for the fixed classroom format. | REJECT | Adds dependency and setup cost without a current quoted-field requirement. Use a maintained CSV parser if input requirements expand. |
| Merge the partial constructor into one ordinary constructor. | ACCEPT for production simplicity; RETAIN partial constructor in this assessment | A single constructor is clearer for this small service, but the exercise explicitly requires demonstrating partial constructors. |

The accepted validation and parsing approach is implemented in the model and both CSV samples. In this small example, parsing is a single pass over loaded lines; a streaming parser would be preferable for large files. The partial constructor is deliberately retained for the assignment, despite the simplification suggestion.

## Task 5 - Feature adoption table

| Feature Name | Adopted/Not Adopted | Implementation Location | Justification |
|---|---|---|---|
| C# 14 `field` keyword | Adopted | `Models\Patient.cs` (`Name`, `Age`) | Concise backing storage while keeping validation and name normalization in property accessors. |
| C# 14 extension members | Adopted | `Services\PatientExtensions.cs` | Keeps senior status and display description outside `Patient`, with readable calls. |
| Collection expressions | Adopted | `Program.cs`, `Services\HealthcareReportService.Initialization.cs`, CSV apps | Concise initialization when the target type is known. |
| C# 14 partial constructors | Adopted | `Services\HealthcareReportService.cs` and `Services\HealthcareReportService.Initialization.cs` | Demonstrates declaration/implementation separation; useful to this exercise, though arguably unnecessary in this small service. |
| Partial events | Not adopted | Not used | There is no event-driven reporting requirement; adding an unused event would complicate the module. |
| Full CSV/RFC 4180 parsing | Not adopted | `FileBasedReport\HealthcareCsvApp.cs` | Current sample has a fixed simple format. A real external CSV feed should use a robust parser. |
| File-based app | Adopted | `FileBasedReport\HealthcareCsvApp.cs` | Demonstrates quick execution without an authored project file. |
| `dotnet project convert` | Adopted | `ConvertedHealthcareCsvApp\HealthcareCsvApp.csproj` and source | Demonstrates moving the same application into a maintainable, configurable project. |

### Benefits and limitations

The adopted C# 14 syntax reduces boilerplate and gives report helpers a clear home. Its trade-off is that newer syntax requires a compatible SDK/compiler and can be unfamiliar to readers. Partial constructors make multi-file implementation possible, but splitting a tiny constructor can hinder navigation. Collection expressions are concise when target types are obvious; avoid them where they make types unclear.

The converted project enables standard build, IDE, test, and dependency workflows. The file-based version remains fast to start. Both CSV examples are intentionally limited: comma splitting does not correctly parse quoted CSV, and reading all lines consumes memory proportional to file size. Healthcare data should be handled only with appropriate privacy controls, auditability, robust parsing, and production validation; this practical sample is not a clinical system.

## Conclusion

The HealthcareReporting project now demonstrates four selected .NET 10/C# 14 features, a validated file-based CSV summary, and conversion of the requested `HealthcareCsvApp.cs` into a normal .NET 10 project. The review favors clear code and data validation over superficial brevity. The main `Program.cs` prints the report, CSV summary, conversion commands, review decisions, and adoption summary so the practical work is visible when run.

