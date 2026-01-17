# Law Pavillion - Library Management API

ASP.NET Core Web API for managing a library catalog with JWT-protected endpoints.

## Requirements
- .NET SDK (matching the project `TargetFramework`)
- SQL Server or LocalDB

## Configure
Update `LawPavillion.Api/appsettings.json`:
- `ConnectionStrings:DefaultConnection` to your SQL Server instance.
- `Jwt:Key` to a long random secret (32+ chars).

## Run
```bash
cd LawPavillion.Api
dotnet run
```

The API seeds sample books on startup.

Swagger UI is available in Development at:
```
http://localhost:<port>/swagger
```
Check the console output to see the actual port.

## Endpoints
- `POST /api/auth/register` - Register a user
- `POST /api/auth/login` - Login and receive JWT
- `GET /api/books` - List books (optional `?search=title&pageNumber=1&pageSize=10`)
- `GET /api/books/{id}` - Get book by id
- `POST /api/books` - Add a book
- `PUT /api/books/{id}` - Update a book
- `DELETE /api/books/{id}` - Delete a book

All `/api/books` endpoints require a bearer token:
```
Authorization: Bearer <jwt>
```

## Test the API (cURL)
Register:
```bash
curl -X POST http://localhost:<port>/api/auth/register \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"demo\",\"password\":\"Password123!\"}"
```

Login:
```bash
curl -X POST http://localhost:<port>/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"demo\",\"password\":\"Password123!\"}"
```

List books (with pagination):
```bash
curl -X GET "http://localhost:<port>/api/books?pageNumber=1&pageSize=5" \
  -H "Authorization: Bearer <jwt>"
```

Create book:
```bash
curl -X POST http://localhost:<port>/api/books \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <jwt>" \
  -d "{\"title\":\"New Book\",\"author\":\"Jane Doe\",\"isbn\":\"123456\",\"publishedDate\":\"2020-01-01\"}"
```

