# Time and Attendance

A **time and attendance system** for managing employees, schedules, vacations and attendance reports, with fingerprint-based sign-in. Written in C# on .NET Framework (2015).

> Imported from the original source repository with its **full commit history** (47 commits). Hard-coded credentials were redacted and the commercial Telerik DLLs and temporary signing keys were removed, so the solution needs your own Telerik license and configuration to build.

## Solution layout (`Employees.sln`)

| Project | Description |
|---|---|
| `Employees` | WPF desktop client: employee management, schedules (calendar view), vacations, fingerprint login screen, attendance reports. MVVM-style view models, Telerik UI controls, NLog logging. |
| `EmployeeService` | WCF service (`Service1.svc`) and Entity Framework model (`AttendanceModel.edmx`) over SQL Server: employees, schedules, holidays, attendance transactions. |
| `EmployeeServiceClient` | Client proxy for the WCF service. |
| `empSyncService` | Windows service (with installer) that synchronises attendance data from devices to the central service and sends e-mail notifications. |
| `TAA.ObjectModel`, `TAA.Reporting`, `TimeAndAttendanceReports` | Shared object model and report generation. |

## Tech stack

C#, WPF, WCF, Entity Framework (database first, SQL Server, Windows authentication), Windows Services, DigitalPersona fingerprint SDK (`DPFP*`), Telerik RadControls, NLog.

## Build

Open `Employees.sln` in Visual Studio, restore NuGet packages, add the Telerik and fingerprint SDK assemblies to `Libs/`, create the `EmployeeDB` database from `AttendanceModel.edmx.sql`, then build.
