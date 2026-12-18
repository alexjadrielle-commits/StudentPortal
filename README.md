# Student Portal Management System

A starter C# Windows Forms project using a 3-layer architecture and Microsoft SQL Server.

## Projects
- **StudentPortal.UI** – Windows Forms presentation layer
- **StudentPortal.BLL** – business rules and validation
- **StudentPortal.DAL** – SQL Server data access
- **StudentPortal.Entities** – shared model classes

## Requirements
- Visual Studio 2022/2026 with the **.NET desktop development** workload
- .NET 10 SDK
- SQL Server LocalDB (or SQL Server with a connection-string change)
- Internet connection on first build to restore `Microsoft.Data.SqlClient`

## Setup
1. Open `StudentPortal.sln` in Visual Studio.
2. Open `Database/StudentPortalDB.sql` in SQL Server Management Studio (SSMS).
3. Execute the complete SQL script.
4. If you are not using LocalDB, edit the connection string in `StudentPortal.DAL/DbConnectionFactory.cs`.
5. In Visual Studio, right-click `StudentPortal.UI` and choose **Set as Startup Project**.
6. Build the solution, then press **F5**.

## Demo login
- Username: `admin`
- Password: `Admin@123`

Change the demo password and credentials before using real student information.

## Included and working starter features
- Admin login with PBKDF2 password verification
- Dashboard
- Student list and search
- Add student with basic validation
- Delete selected student with confirmation
- SQL Server database script and sample student record

## Planned next modules
Enrollment, grade management, attendance monitoring, announcements, and student-role dashboard are not implemented in this starter version yet.

## Connection string
Default:
`Server=(localdb)\MSSQLLocalDB;Database=StudentPortalDB;Trusted_Connection=True;TrustServerCertificate=True;`

For SQL Server Express, a common example is:
`Server=localhost\SQLEXPRESS;Database=StudentPortalDB;Trusted_Connection=True;TrustServerCertificate=True;`

Use the server instance installed on your own computer.
