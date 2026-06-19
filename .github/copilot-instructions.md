# Copilot Instructions for User Management API

## Project Overview
User Management API - A comprehensive ASP.NET Core 8 Web API for managing user records for TechHive Solutions.

## Architecture
- **Framework:** ASP.NET Core 8
- **Database:** SQL Server (LocalDB for development)
- **ORM:** Entity Framework Core
- **API Documentation:** Swagger/OpenAPI

## Project Structure
```
├── Controllers/     # API endpoints (UsersController.cs)
├── Models/         # Data models (User.cs)
├── Data/           # EF Core DbContext (ApplicationDbContext.cs)
├── Migrations/     # Database migrations
├── Properties/     # Configuration files
├── Program.cs      # Application startup
└── Migrations/     # Database schema migrations
```

## Getting Started

### Prerequisites
- .NET 8 SDK installed
- SQL Server or LocalDB
- Visual Studio Code or Visual Studio 2022

### Build & Run
```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run application (auto-applies migrations)
dotnet run

# With auto-reload
dotnet watch run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

### Swagger Documentation
Access interactive API docs at: `https://localhost:5001/swagger`

## API Endpoints

### GET Endpoints
- `GET /api/users` - Retrieve all users
- `GET /api/users/{id}` - Retrieve specific user

### POST Endpoints
- `POST /api/users` - Create new user

### PUT Endpoints
- `PUT /api/users/{id}` - Update existing user

### DELETE Endpoints
- `DELETE /api/users/{id}` - Delete user

## Testing
Import `UserManagementAPI.postman_collection.json` into Postman for comprehensive API testing.

## Key Features
✅ Full CRUD operations with async/await
✅ Data validation (required fields, email uniqueness)
✅ Structured logging with ILogger
✅ Entity Framework Core with LocalDB
✅ Swagger API documentation
✅ CORS support for cross-origin requests
✅ Comprehensive error handling

## Development Tips
- Use Swagger UI to test endpoints during development
- Check logs in console for operation details
- Database migrations run automatically on startup
- Email field has unique constraint at database level

## Important Files
- `README.md` - Full project documentation
- `TESTING_AND_COPILOT_ASSISTANCE.md` - Testing guide and Copilot assistance documentation
- `UserManagementAPI.postman_collection.json` - Postman test collection

## Database Connection
Default connection string (appsettings.json):
```
Server=(localdb)\\mssqllocaldb;Database=UserManagementDB;Trusted_Connection=true;
```

## Future Enhancements (Recommended)
- Add JWT authentication
- Implement role-based authorization
- Add request filtering/sorting
- Implement pagination for large datasets
- Add rate limiting
- Add comprehensive unit tests
