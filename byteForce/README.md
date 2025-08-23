Setup Instructions
==================
    Backend (ASP.NET Core Web API)
        Clone the repository
            git clone <repo-url>
            cd EmployeeManagement.API

    Update appsettings.json with your SQL Server connection string.
        Apply migrations and create the database:
        dotnet ef database update

    Run the API:
        dotnet run

🔹 Frontend (Angular)
=====================
    Navigate to the Angular project:
        cd EmployeeManagement.UI
    
    Install dependencies:
        npm install

    Update environment.ts with your API base URL.
    Run the Angular application:
        ng serve

🔹 Database
============
The project uses Entity Framework Core Code First with migrations.
Running dotnet ef database update will create the required Employees table.

Assumptions
=============
Email must be unique (validated both in DB and API).
Soft delete is handled by setting IsActive = 0 using the PUT API, instead of a separate DELETE endpoint.
CreatedDate is automatically set by the database.
Default employee status is active (IsActive = 1).