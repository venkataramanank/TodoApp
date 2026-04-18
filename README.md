# TodoApp

Small full-stack todo app built with ASP.NET Core and React.

## Stack

- Backend: ASP.NET Core Web API (.NET 10), EF Core, SQLite, FluentValidation
- Frontend: React, TypeScript, Vite, React Query, Axios
- Tests: xUnit (backend), Vitest + React Testing Library (frontend)

## Layout

- backend/TodoApp.API: API project
- backend/TodoApp.API.Tests: backend functional tests
- frontend: React app

## Features

- Create, read, update, and delete todos
- User-scoped data through X-User-Id
- Filtering, sorting, and pagination
- Request validation and consistent error responses
- Swagger docs for API exploration

## Run Locally

### Prerequisites

- .NET SDK 10
- Node.js 18+
- npm

### Start Backend

```bash
cd backend/TodoApp.API
dotnet restore
dotnet ef database update
dotnet run
```

Backend URLs:

- http://localhost:5080
- http://localhost:5080/swagger

### Start Frontend

In another terminal:

```bash
cd frontend
npm install
npm run dev
```

Frontend URL:

- http://localhost:5173

### Run with Docker

```bash
docker compose up --build
```

Docker URLs:

- Frontend: http://localhost:5173
- Backend API: http://localhost:5080
- Swagger: http://localhost:5080/swagger

## API

Base URL:

- http://localhost:5080/api

Required header:

- X-User-Id: 00000000-0000-0000-0000-000000000001

Routes:

- GET /api/todos
- GET /api/todos/{id}
- POST /api/todos
- PUT /api/todos/{id}
- DELETE /api/todos/{id}
- GET /api/health

Update due date behavior:

- Send dueDate with a future value to set/update it.
- Send clearDueDate=true to clear an existing due date.
- Do not send both dueDate and clearDueDate=true in the same request.
- Due dates are validated against the current UTC time on the backend.

## Tests

Backend:

```bash
cd backend/TodoApp.API.Tests
dotnet test
```

Frontend:

```bash
cd frontend
npm test -- --run
```

## Build

Backend:

```bash
cd backend/TodoApp.API
dotnet publish -c Release -o ./publish
```

Frontend:

```bash
cd frontend
npm run build
```

## Frontend Config

Set the API URL in frontend/.env:

```env
VITE_API_URL=http://localhost:5080/api
```

## Design Notes

- User scoping is handled with the `X-User-Id` header. This is a lightweight stand-in for real authentication so ownership rules are explicit in the API.
- SQLite keeps local setup simple and reproducible.
- React Query handles API caching and invalidation for the UI.
- If this were extended further, the next steps would be real authentication and a production database such as Postgres, while building on the existing Docker-based local workflow.

## Notes

- Local development uses SQLite.
- Backend integration tests use EF Core in-memory database.
- CORS is open in local development.
