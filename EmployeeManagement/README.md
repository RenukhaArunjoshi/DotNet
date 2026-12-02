# Employee Management System
Open EmployeeManagement.sln in Visual Studio with the ASP.NET and web development workload and .NET Framework 4.8 targeting pack.
Run Database/Setup.sql within the EmployeeManagement project against (localdb)\MSSQLLocalDB using SQL Server Object Explorer or sqlcmd:
    sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i EmployeeManagement\Database\Setup.sql
For SQL Server Express change Data Source in Web.config to .\SQLEXPRESS.
Set Default.aspx as start page and press Ctrl+F5 (IIS Express).
The page supports adding, editing, deleting and clearing employee data. Use a dot for salary decimals.
This is a local learning application, not an authenticated production system.
