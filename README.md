# Library Management System

A comprehensive library management system built with Clean Architecture and MediatR in C# using ASP.NET Core Web API, with an Angular frontend. Supports adding, removing, and searching for books.

## Quick Start - One Command Starts Everything

###  Recommended: Startup Scripts (Starts Both Frontend & Backend)

**Windows - Double Click:**

Double-click: START.bat


**Windows - PowerShell:**
powershell
.\start.ps1


Linux/Mac:**
bash
chmod +x start.sh
./start.sh

What happens:
- ✅ Backend API starts automatically
- ✅ Frontend starts automatically
- ✅ Browser opens automatically
- ✅ Two terminal windows open (keep both running)

💡 TIP: The startup scripts start BOTH the frontend AND backend automatically. You don't need to start them separately!**

## Project Structure

- **LibraryManagementSystem.Domain**: Core entities and business rules
- **LibraryManagementSystem.Application**: Use cases, DTOs, and MediatR commands/queries
- **LibraryManagementSystem.Infrastructure**: Data persistence (SQLite with Entity Framework Core)
- **LibraryManagementSystem.API**: ASP.NET Core Web API controllers
- **LibraryManagementSystem.Tests**: Unit tests using xUnit and Moq
- **LibraryManagementSystem.Frontend**: Angular application with Material UI

## Setup Instructions

### Backend (C# API)

1. **Prerequisites**: .NET 6.0 or later SDK installed
2. **Navigate to API project**:
   bash
   cd LibraryManagementSystem.API
  
3. **Restore dependencies**:
   bash
   dotnet restore
   
4. **Install required NuGet packages**:
   bash
   dotnet add package MediatR.Extensions.Microsoft.DependencyInjection
  
5. **Build the solution**:
   bash
   dotnet build
   
6. **Run the API**:
   bash
   dotnet run
   
7. **Access Swagger UI**: Navigate to `https://localhost:61227/swagger` to test the API endpoints

### Frontend (Angular)

1. **Prerequisites**: Node.js and npm installed, Angular CLI (`npm install -g @angular/cli`)
2. **Navigate to Frontend project**:
   bash
   cd LibraryManagementSystem.Frontend
   ```
3. **Install dependencies**:
   bash
   npm install
   
4. **Install Angular Material** (if not already installed):
   ```bash
   ng add @angular/material
   ```
5. **Update API URL**: Edit `src/environments/environment.ts` to match your API port
6. **Run the Angular app**:
   ```bash
   ng serve
   ```
7. **Access the application**: Navigate to `http://localhost:4200`

### Unit Tests

1. **Navigate to Tests project**:
   ```bash
   cd LibraryManagementSystem.Tests
   ```
2. **Install required packages**:
   ```bash
   dotnet add package Moq
   dotnet add package xunit
   ```
3. **Run tests**:
   ```bash
   dotnet test
   ```

## API Endpoints

- **POST /api/books**: Add a new book (JSON body with Title, Author, ISBN, PublicationYear)
- **GET /api/books/{id}**: Retrieve a book by ID
- **GET /api/books/search?searchTerm={term}**: Search books by title, author, or ISBN
- **DELETE /api/books/{id}**: Remove a book by ID

## Features

- Clean Architecture with separation of concerns
- MediatR for CQRS pattern implementation
- In-memory repository for data storage (easily replaceable with database)
- RESTful API with Swagger documentation
- Angular frontend with Material Design
- Responsive UI with search functionality
- Unit tests for application layer
- CORS configuration for frontend-backend communication

## Technologies Used

### Backend
- C# / .NET 6+
- ASP.NET Core Web API
- MediatR
- xUnit (testing)
- Moq (mocking)

### Frontend
- Angular
- Angular Material
- TypeScript
- RxJS

## Database

- **SQLite**: Lightweight file-based database (`library.db`)
- **Entity Framework Core**: ORM for data access
- **Auto-created**: Database is automatically created on first run
- **Persistent**: Data survives application restarts
- **Location**: `library.db` file in the API project directory

## Assumptions

- Uses SQLite for persistent data storage
- No authentication implemented (can be added for production use)
- Basic validation on both frontend and backend
- CORS configured to allow requests from `http://localhost:4200`

## Future Enhancements

- Add authentication and authorization
- Implement Entity Framework with SQL database
- Add pagination for book list
- Implement book editing functionality
- Add more comprehensive validation
- Deploy to cloud platform (Azure/AWS)
