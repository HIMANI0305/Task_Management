# Task Management System

A complete Task Management System with Admin and Employee roles, built using .NET Core API, MVC, JWT Authentication, and PostgreSQL.

## Features

### Admin Features
- Create, view, and delete projects
- View all employees and tasks
- Compare actual task duration with estimated duration to measure estimation accuracy
- Delete any task

### Employee Features
- Login with JWT token authentication
- Create tasks within projects
- Update task details (Start Date, End Date)
- View and update profile (excluding email and password)
- Change password separately

### Task Management
- Task status auto-updates to "Completed" when End Date is set
- Estimation accuracy calculation: (EstimatedDays / ActualDays) * 100%

## Technology Stack

- **Backend**: .NET Core 8.0 API
- **Frontend**: ASP.NET Core MVC
- **Database**: PostgreSQL
- **Authentication**: JWT (JSON Web Tokens)
- **Architecture**: Repository Pattern

## Project Structure

```
Task_Management_API/
├── TaskManagement.API/           # Web API project
│   ├── Controllers/              # API Controllers
│   ├── Services/                 # JWT Service
│   └── Program.cs               # API Configuration
├── TaskManagement.MVC/          # MVC Frontend
│   ├── Controllers/             # MVC Controllers
│   ├── Views/                   # Razor Views
│   └── Services/                # API Services
├── TaskManagement.Repository/   # Data Access Layer
│   ├── Data/                    # DbContext
│   ├── Interfaces/              # Repository Interfaces
│   └── Implementations/         # Repository Implementations
├── TaskManagement.Models/      # Domain Models
│   ├── Entities/                # Entity classes
│   ├── DTOs/                    # Data Transfer Objects
│   └── ViewModels/              # View Models
└── database.sql               # PostgreSQL Database Script
```

## Setup Instructions

### 1. Database Setup

1. Open PostgreSQL (pgAdmin or psql)
2. Create a new database named `API`
3. Run the `database.sql` script to create tables and insert sample data

```sql
-- In psql:
\c API
\i database.sql
```

### 2. Configuration

Update `appsettings.json` in TaskManagement.API if needed:

```
json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=API;Username=postgres;Password=admin123"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyForJWTAuthentication2024!",
    "Issuer": "TaskManagementAPI",
    "Audience": "TaskManagementMVC"
  }
}
```

### 3. Run the Application

1. Build the solution:
```
bash
dotnet build Task_Management_API.sln
```

2. Run the API (in one terminal):
```
bash
cd TaskManagement.API
dotnet run
```
API will be available at: https://localhost:7001

3. Run the MVC (in another terminal):
```
bash
cd TaskManagement.MVC
dotnet run
```
MVC will be available at: https://localhost:7000

### 4. Login Credentials

After running the database script, you can login with:

**Admin Account:**
- Email: admin@taskmanager.com
- Password: admin123

**Employee Account:**
- Email: john@taskmanager.com
- Password: admin123

## API Endpoints

### Authentication
- POST `/api/auth/login` - Login
- POST `/api/auth/register` - Register
- POST `/api/auth/change-password` - Change Password

### Projects (Admin only for Create/Delete)
- GET `/api/project` - Get all projects
- GET `/api/project/{id}` - Get project by ID
- POST `/api/project` - Create project
- PUT `/api/project/{id}` - Update project
- DELETE `/api/project/{id}` - Delete project

### Tasks
- GET `/api/task` - Get all tasks (Admin) or user's tasks (Employee)
- GET `/api/task/{id}` - Get task by ID
- POST `/api/task` - Create task
- PUT `/api/task/{id}` - Update task
- DELETE `/api/task/{id}` - Delete task (Admin only)
- GET `/api/task/accuracy/{id}` - Get task accuracy

### Employees
- GET `/api/employee` - Get all employees (Admin)
- GET `/api/employee/{id}` - Get employee by ID
- GET `/api/employee/me` - Get current user
- PUT `/api/employee/{id}` - Update employee profile

## Task Accuracy Calculation

When a task is completed (End Date is set), the system calculates:

- **Actual Days** = EndDate - StartDate
- **Accuracy %** = (EstimatedDays / ActualDays) * 100

Example:
- Estimated: 5 days
- Actual: 4 days
- Accuracy: (5/4) * 100 = 125% (completed early!)

## Notes

- Password hashing is done using BCrypt
- JWT tokens are valid for 30 minutes
- The system automatically sets task status to "Completed" when EndDate is provided
