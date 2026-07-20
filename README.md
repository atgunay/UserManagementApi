![.NET](https://img.shields.io/badge/.NET-8-purple)

![SQL Server](https://img.shields.io/badge/SQLServer-Database-red)

![JWT](https://img.shields.io/badge/Auth-JWT-blue)

![License](https://img.shields.io/badge/license-MIT-green)

#### Notice

This project was developed for learning purposes to practice C#, ASP.NET Core, Entity Framework Core, JWT authentication, and RESTful API design.

It demonstrates common backend development concepts and is intended as an educational project. It is **not designed or maintained for production use**.

# User Management API

A RESTful ASP.NET Core Web API that demonstrates user authentication and account management using JWT, Entity Framework Core, Repository Pattern, and SQL Server.

---

## Features

- User Registration
- User Login
- JWT Authentication
- Password Reset
- Repository Pattern
- Service Layer Architecture
- Entity Framework Core
- SQL Server
- Swagger Documentation

---

## Technologies

- ASP.NET Core 8
- C#
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- Swagger / OpenAPI

---

## Project Structure

```
UserManagementApi
│
├── Controllers
├── DTOs
├── Models
├── Repositories
├── Services
├── Data
├── Properties
├── Program.cs
└── appsettings.json
```

---

## Getting Started

Clone the repository

```bash
git clone https://github.com/atgunay/UserManagementApi.git
```

Navigate to the project

```bash
cd UserManagementApi
```

Restore packages

```bash
dotnet restore
```

Run the application

```bash
dotnet run
```

---

## Configuration

Create an `appsettings.json` file based on `appsettings.Example.json`.

Update:

- SQL Server connection string
- JWT Secret Key
- JWT Issuer
- JWT Audience

---

## API Endpoints

| Method | Endpoint | Description |
|---------|----------|-------------|
| POST | /api/Auth/register | Register a new user |
| POST | /api/Auth/login | Authenticate user |
| POST | /api/Auth/reset-password | Reset user password |
| GET | /api/Auth/users | Lists all users (Valid token needed) |

---

## Authentication

This API uses **JWT Bearer Authentication**.

After a successful login, include the token in the Authorization header:

```
Authorization: Bearer YOUR_TOKEN
```

---

## Swagger

Swagger UI is enabled for testing the API.

```
https://localhost:5XXX/swagger
```

---

## Architecture

This project follows a layered architecture.

```
Controllers
      │
      ▼
Services
      │
      ▼
Repositories
      │
      ▼
Database
```

---

## Future Improvements

- Refresh Tokens
- Role Based Authorization
- Email Verification
- Docker Support
- Unit Tests
- Global Exception Middleware

---

## License

This project is licensed under the MIT License.