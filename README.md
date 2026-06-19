# User Management API

A comprehensive ASP.NET Core Web API for managing user records, built for TechHive Solutions.

## Project Overview

This API provides full CRUD (Create, Read, Update, Delete) functionality for managing user records in an internal tools system. The API supports operations by the HR and IT departments for efficient user management.

## Architecture

- **Framework**: ASP.NET Core 8
- **Database**: SQL Server with Entity Framework Core
- **API Documentation**: Swagger/OpenAPI

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs       # CRUD endpoints for user management
├── Data/
│   └── ApplicationDbContext.cs   # Entity Framework Core database context
├── Models/
│   └── User.cs                   # User entity model
├── Properties/
│   └── launchSettings.json       # API launch configuration
├── Program.cs                    # Application startup configuration
├── appsettings.json             # Configuration settings
└── UserManagementAPI.csproj      # Project file with dependencies
```

## API Endpoints

### Users Controller (`/api/users`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | Retrieve all users |
| GET | `/api/users/{id}` | Retrieve a specific user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user by ID |

## User Model

```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@company.com",
  "phoneNumber": "+1-555-0123",
  "department": "Engineering",
  "createdAt": "2026-06-18T10:30:00Z",
  "updatedAt": "2026-06-18T10:30:00Z"
}
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server or LocalDB
- Visual Studio 2022 or VS Code
- Postman (for API testing)

### Setup Instructions

1. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

2. **Create database and apply migrations:**
   ```bash
   dotnet ef database update
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI:**
   Navigate to `https://localhost:5001/swagger` to view and test API endpoints

## Features

- ✅ **Full CRUD Operations**: Create, read, update, and delete users
- ✅ **Data Validation**: Email uniqueness, required fields validation
- ✅ **Error Handling**: Comprehensive error responses with meaningful messages
- ✅ **Logging**: Built-in logging for all operations
- ✅ **CORS Support**: Cross-origin requests enabled
- ✅ **Swagger Documentation**: Interactive API documentation via Swagger UI
- ✅ **Entity Framework Core**: ORM for database operations
- ✅ **Async/Await**: Asynchronous operations for better performance

## Example Requests

### Create a User (POST)

```bash
curl -X POST "https://localhost:5001/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Smith",
    "email": "jane.smith@company.com",
    "phoneNumber": "+1-555-9876",
    "department": "HR"
  }'
```

### Get All Users (GET)

```bash
curl -X GET "https://localhost:5001/api/users"
```

### Get User by ID (GET)

```bash
curl -X GET "https://localhost:5001/api/users/1"
```

### Update a User (PUT)

```bash
curl -X PUT "https://localhost:5001/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Smith",
    "email": "jane.smith@company.com",
    "phoneNumber": "+1-555-9876",
    "department": "IT"
  }'
```

### Delete a User (DELETE)

```bash
curl -X DELETE "https://localhost:5001/api/users/1"
```

## How Microsoft Copilot Assisted

- **Project Scaffolding**: Copilot helped establish the complete ASP.NET Core Web API project structure with proper folder organization
- **Entity Framework Configuration**: Assisted in configuring DbContext with proper data annotations and relationships
- **CRUD Endpoints**: Generated comprehensive API endpoints with proper HTTP status codes and error handling
- **Data Validation**: Implemented validation logic for required fields and unique email constraints
- **Logging Integration**: Added structured logging throughout the application for debugging and monitoring
- **API Documentation**: Enabled Swagger/OpenAPI for automatic API documentation
- **Error Handling**: Implemented consistent error responses across all endpoints
- **CORS Configuration**: Set up CORS policies for cross-origin requests

## Testing with Postman

1. Download and install [Postman](https://www.postman.com/downloads/)
2. Import the API by using: `https://localhost:5001/swagger/v1/swagger.json`
3. Test each endpoint:
   - Create users with POST
   - Retrieve users with GET
   - Update users with PUT
   - Delete users with DELETE

## Database Schema

### Users Table

| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | Primary Key, Identity |
| FirstName | nvarchar(100) | Required |
| LastName | nvarchar(100) | Required |
| Email | nvarchar(255) | Required, Unique |
| PhoneNumber | nvarchar(max) | Optional |
| Department | nvarchar(max) | Optional |
| CreatedAt | datetime2 | Required, Default: UTC Now |
| UpdatedAt | datetime2 | Optional |

## License

This project is developed for TechHive Solutions.
