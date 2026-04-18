# TodoApp

A full-stack Todo application built with ASP.NET Core backend and React frontend, featuring user-scoped todos with CRUD operations, filtering, pagination, and real-time updates.

## Features

- **User-Scoped Todos**: Each user has their own set of todos, identified via `X-User-Id` header
- **CRUD Operations**: Create, read, update, and delete todos
- **Filtering & Pagination**: Filter by status (complete/incomplete) and priority (low/medium/high), with sortable pagination
- **Real-Time Updates**: Frontend uses React Query for efficient data fetching and caching
- **Validation**: Input validation on both frontend and backend
- **Responsive UI**: Clean, modern interface with CSS styling
- **API Documentation**: Swagger/OpenAPI documentation for backend endpoints

## Architecture

### Backend (ASP.NET Core)
- **Framework**: .NET 10.0, ASP.NET Core Web API
- **ORM**: Entity Framework Core with SQLite database
- **Validation**: FluentValidation for request models
- **Documentation**: Swashbuckle (Swagger)
- **Architecture**: MVC pattern with service layer for business logic

### Frontend (React)
- **Framework**: React 18 with TypeScript
- **Build Tool**: Vite
- **State Management**: React Query v5 for server state
- **HTTP Client**: Axios with interceptors
- **Styling**: Custom CSS

## Tech Stack

- **Backend**: C#, ASP.NET Core, Entity Framework Core, SQLite, FluentValidation, Swashbuckle
- **Frontend**: TypeScript, React, Vite, React Query, Axios
- **Database**: SQLite (development), configurable for production
- **Deployment**: Local development with hot reload

## Prerequisites

- .NET 10.0 SDK
- Node.js 18+ and npm
- Git

## Setup Instructions

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd backend/TodoApp.API
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run database migrations:
   ```bash
   dotnet ef database update
   ```

4. Start the backend server:
   ```bash
   dotnet run --urls http://localhost:5001
   ```

The API will be available at `http://localhost:5001` with Swagger docs at `http://localhost:5001/swagger`.

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm run dev
   ```

The app will be available at `http://localhost:5173` (or next available port).

### Environment Configuration

For production deployment, configure the following environment variables:

- `ASPNETCORE_ENVIRONMENT`: Set to `Production`
- `ConnectionStrings__DefaultConnection`: Database connection string (defaults to SQLite file)
- `ASPNETCORE_URLS`: Server URLs (defaults to http://localhost:5000)

## API Endpoints

- `GET /api/todos` - Get paginated todos with optional filters
- `POST /api/todos` - Create a new todo
- `PUT /api/todos/{id}` - Update an existing todo
- `DELETE /api/todos/{id}` - Delete a todo

All endpoints require `X-User-Id` header for user scoping.

## Database Schema

- **Users**: Stores user information
- **Todos**: Stores todo items with foreign key to Users
  - Fields: Id, Title, Description, IsComplete, Priority, DueDate, CreatedAt, UpdatedAt, UserId

## Development

### Running Tests

Backend tests (if implemented):
```bash
cd backend/TodoApp.API
dotnet test
```

Frontend tests (if implemented):
```bash
cd frontend
npm test
```

### Building for Production

Backend:
```bash
cd backend/TodoApp.API
dotnet publish -c Release
```

Frontend:
```bash
cd frontend
npm run build
```

## Production Considerations

- **Security**: Implement authentication/authorization, HTTPS, input sanitization
- **Performance**: Add caching, database indexing, CDN for static assets
- **Monitoring**: Add logging, health checks, metrics
- **Scalability**: Consider database migration to PostgreSQL/MySQL, containerization with Docker
- **Error Handling**: Global exception handling, user-friendly error messages
- **CORS**: Configured for development; restrict origins in production

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make changes with clean, well-structured code
4. Test thoroughly
5. Submit a pull request

## License

This project is licensed under the MIT License.