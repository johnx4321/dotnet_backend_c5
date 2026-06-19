# User Management API - Quick Reference Guide

## 🚀 Quick Start

```bash
cd /Users/samarthms/Documents/net_backend
dotnet run
```

Access API: `https://localhost:5001/api/users`  
View Docs: `https://localhost:5001/swagger`

---

## 📋 API Endpoints Quick Reference

### Create User
```bash
curl -X POST "https://localhost:5001/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john@company.com",
    "phoneNumber": "+1-555-0123",
    "department": "Engineering"
  }'
```

### Get All Users
```bash
curl "https://localhost:5001/api/users"
```

### Get User by ID
```bash
curl "https://localhost:5001/api/users/1"
```

### Update User
```bash
curl -X PUT "https://localhost:5001/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john@company.com",
    "department": "IT"
  }'
```

### Delete User
```bash
curl -X DELETE "https://localhost:5001/api/users/1"
```

---

## 🗄️ Database

**Default Database:** UserManagementDB (LocalDB)  
**Connection String:** `Server=(localdb)\mssqllocaldb;Database=UserManagementDB;Trusted_Connection=true;`

Migrations run automatically on application startup.

---

## 📊 Response Examples

### Success: Get User (200 OK)
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@company.com",
  "phoneNumber": "+1-555-0123",
  "department": "Engineering",
  "createdAt": "2026-06-18T10:30:00Z",
  "updatedAt": null
}
```

### Error: User Not Found (404)
```json
{
  "message": "User with ID 999 not found"
}
```

### Error: Email Already Exists (400)
```json
{
  "message": "Email already exists"
}
```

### Error: Validation Failed (400)
```json
{
  "message": "Email is required"
}
```

---

## 🛠️ Development Commands

| Command | Purpose |
|---------|---------|
| `dotnet build` | Build project |
| `dotnet run` | Run application |
| `dotnet watch run` | Run with auto-reload |
| `dotnet restore` | Restore NuGet packages |

---

## ✨ Key Features Implemented

- ✅ **Full CRUD** - Create, Read, Update, Delete users
- ✅ **Validation** - Required fields, email uniqueness
- ✅ **Async/Await** - Non-blocking operations
- ✅ **Logging** - Structured logging for debugging
- ✅ **Error Handling** - Meaningful error messages
- ✅ **Swagger Docs** - Interactive API documentation
- ✅ **CORS** - Cross-origin requests enabled
- ✅ **Database** - Entity Framework Core with SQL Server

---

## 📝 User Model

```json
{
  "id": 0,
  "firstName": "string (required, max 100 chars)",
  "lastName": "string (required, max 100 chars)",
  "email": "string (required, unique, max 255 chars)",
  "phoneNumber": "string (optional)",
  "department": "string (optional)",
  "createdAt": "datetime",
  "updatedAt": "datetime (nullable)"
}
```

---

## 🧪 Testing with Postman

1. Import `UserManagementAPI.postman_collection.json`
2. Ensure API is running (`dotnet run`)
3. Execute test requests from the collection
4. Verify response status codes and data

---

## 📚 Additional Resources

- [README.md](README.md) - Full documentation
- [TESTING_AND_COPILOT_ASSISTANCE.md](TESTING_AND_COPILOT_ASSISTANCE.md) - Testing guide
- [.github/copilot-instructions.md](.github/copilot-instructions.md) - Development instructions

---

## 🎯 How Copilot Assisted

Microsoft Copilot helped with:
- Project scaffolding and structure
- Entity Framework Core configuration
- CRUD endpoint implementation
- Data validation and error handling
- Swagger documentation setup
- Best practices and patterns

See [TESTING_AND_COPILOT_ASSISTANCE.md](TESTING_AND_COPILOT_ASSISTANCE.md) for detailed documentation.
