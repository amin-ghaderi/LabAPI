# LabAPI

## Description

LabAPI is a minimal ASP.NET Core Web API built using Entity Framework Core and SQLite. The project demonstrates how to create and manage a RESTful API with basic CRUD operations. Swagger is integrated for interactive API documentation and testing.

## Features

- ASP.NET Core Minimal API
- Entity Framework Core integration
- SQLite database
- RESTful endpoints
- CRUD operations (Create, Read, Delete)
- Swagger (OpenAPI) documentation
- Dependency Injection
- Code-First approach with EF Core Migrations

## Technologies Used

- .NET
- ASP.NET Core
- Entity Framework Core
- SQLite
- Swagger (Swashbuckle)

## Project Structure

- `Data/AppDbContext.cs` – Database context configuration
- `Models/Post.cs` – Post entity model
- `Migrations/` – Entity Framework Core migrations
- `Program.cs` – Application configuration and endpoints
- `Properties/launchSettings.json` – Application launch settings
- `appsettings.json` – Application configuration

## API Endpoints

- `GET /` – Returns a welcome message
- `GET /posts` – Retrieves all posts
- `POST /posts` – Creates a new post
- `DELETE /posts/{id}` – Deletes a post by ID

## Getting Started

### Prerequisites

- .NET SDK installed

### Installation and Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/amin-ghaderi/LabAPI.git
   ```

2. Navigate to the project directory:

   ```bash
   cd LabAPI
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Apply migrations and create the database:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. Open Swagger in your browser:

   https://localhost:7158/swagger

## Database

The project uses SQLite with Entity Framework Core in a Code-First approach. The database file is generated automatically after running migrations.

## License

This project is intended for educational purposes.
