# ExploreKosova

ExploreKosova is a full-stack tourism and smart-city application for discovering places across Kosovo. It includes an ASP.NET Core REST API and a React frontend with category browsing, nearby-place search, ratings, reviews, favorites, JWT authentication, and admin management.

## Features

- Browse tourist places and categories
- Search for places near a map location
- View place details, images, and average ratings
- Register, log in, and change passwords
- Add reviews and manage favorites
- Create, update, and delete places, categories, and images as an administrator
- Interactive API documentation with Swagger in development

## Tech Stack

**Backend**
- ASP.NET Core 10
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT bearer authentication
- AutoMapper
- Swagger/OpenAPI

**Frontend**
- React 19
- React Router
- Axios
- Bootstrap
- React Leaflet

## Project Structure

```text
Application/       Application project
Domain/            Entities, DTOs, interfaces, mappers, and domain helpers
Infrastructure/    EF Core database context, migrations, and repositories
SmartCity-API/     ASP.NET Core API controllers and configuration
SmartCityTest/     Automated tests
frontend/          React application
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) or SQL Server Express
- [Node.js](https://nodejs.org/) and npm
- [Entity Framework CLI](https://learn.microsoft.com/ef/core/cli/dotnet) (`dotnet tool install --global dotnet-ef`)

## Backend Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/Leart2003/ExploreKosova-API.git
   cd ExploreKosova-API
   ```

2. Update the database connection string in `SmartCity-API/appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=ExploreKosova;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

   Replace `YOUR_SERVER` with your SQL Server instance name. For SQL authentication, use a connection string containing `User Id` and `Password` instead.

3. Configure the JWT settings in `SmartCity-API/appsettings.json`:

   ```json
   {
     "Jwt": {
       "Key": "YOUR_LONG_RANDOM_SECRET_KEY",
       "Issuer": "SmartCityAPI",
       "Audience": "SmartCityClient",
       "ExpiresInMinutes": 1440
     }
   }
   ```

   Use environment variables or user secrets for local secrets in non-demo environments.

4. Apply the database migrations:

   ```bash
   dotnet ef database update \
     --project Infrastructure/Infrastructure.csproj \
     --startup-project SmartCity-API/SmartCity-API.csproj
   ```

5. Run the API:

   ```bash
   dotnet run --project SmartCity-API/SmartCity-API.csproj
   ```

The API is available at `https://localhost:7081` and `http://localhost:5215`. Swagger is available at `/swagger` while the application runs in development mode.

## Frontend Setup

1. Install dependencies:

   ```bash
   cd frontend
   npm install
   ```

2. Create or update `frontend/.env`:

   ```env
   REACT_APP_API_BASE_URL=https://localhost:7081/api
   ```

3. Start the frontend:

   ```bash
   npm start
   ```

The React application runs at `http://localhost:3000`.

## API Routes

| Resource | Base route | Purpose |
| --- | --- | --- |
| Authentication | `/api/Auth` | Register, log in, and change passwords |
| Places | `/api/Places` | List, search, create, update, and delete places |
| Categories | `/api/Category` | Manage place categories |
| Reviews | `/api/Reviews` | Create, list, and delete reviews |
| Favorites | `/api/Favorite` | Manage the authenticated user's favorites |
| Place images | `/api/PlaceImage` | Manage place images |

Write operations for places, categories, and place images require the `Admin` role. Review and favorite operations require authentication.

## Running Tests

Run the test project from the repository root:

```bash
dotnet test
```

## Configuration

- CORS allows the frontend origin `http://localhost:3000`.
- The frontend API URL is configured through `REACT_APP_API_BASE_URL`.
- Database and JWT configuration are read from `SmartCity-API/appsettings.json` and standard ASP.NET Core configuration sources.

## License

No license has been specified for this project.
