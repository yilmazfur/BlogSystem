# Blog Posts API - Event Sourcing + CQRS

A modern REST API built with .NET 8 implementing **Hexagonal Architecture**, **CQRS**, and **Event Sourcing** patterns for managing blog posts and authors.

## Table of Contents

- [Quick Start with Docker - Option 1](#quick-start-with-docker---option-1)
- [API Endpoints](#api-endpoints)
- [Configuration](#configuration)
- [Testing](#testing)
- [Technology Stack](#technology-stack)



---

##  Quick Start with Docker - Option 1

Prerequisites 
- [Docker Desktop](https://www.docker.com/products/docker-desktop) installed and running

The easiest way to run the application is using Docker Compose:
# Clone the repository

git clone <https://github.com/yilmazfur/BloggingSystem>

cd BloggingSystem

docker compose up --build

**Services will start:**
- **API**: http://localhost:8080
- **Swagger UI**: http://localhost:8080/swagger
- **SQL Server**: localhost:1433 (sa/Your_password123)

The database will be automatically created and seeded with sample authors on first run.
<img width="1077" height="380" alt="image" src="https://github.com/user-attachments/assets/5f63ec5a-c34e-45a9-a3ce-e8bafe2dfd15" />


---

##  API Endpoints

### **POST /post**
Creates a new blog post.

Sample Request:
<img width="1352" height="1082" alt="image" src="https://github.com/user-attachments/assets/bfdcc322-034d-4442-a7d4-26b1fa71f634" />


### **GET /post/{id}**
Retrieves a blog post by ID.

Sample Request:
<img width="1332" height="890" alt="image" src="https://github.com/user-attachments/assets/7bc9100a-12ff-47c8-8949-5039b05a5c07" />


**Query Parameters:**
- `includeAuthor` (optional, boolean, default: `false`) - Include author details in the response

**Response:** `404 Not Found` (if post doesn't exist)

---

##  Configuration

### Feature Flags

Configure query strategy in `appsettings.json`:
{
  "FeatureFlags": {
    "UseCqrsProjection": true
  }
}
- `true`: Use optimized read model (fast, recommended for production)
- `false`: Use event sourcing replay (slower, useful for debugging/auditing)

### Connection Strings

**Default (if not configured):**Server=localhost;Database=BlogSystem;Trusted_Connection=True;TrustServerCertificate=True;

**Docker environment:**Server=db;Database=BlogSystem;User Id=sa;Password=Your_password123;TrustServerCertificate=True;Encrypt=False;
### Seed Data

The database is automatically seeded with two sample authors on first run:
- **John Doe** (ID: `11111111-1111-1111-1111-111111111111`)
- **Jane Smith** (ID: `22222222-2222-2222-2222-222222222222`)

You can use these IDs when creating posts.

---

##  Testing

### Run All Tests
dotnet test
### Run Tests with Coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
### Generate HTML Coverage Report
# Install ReportGenerator (one-time)
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate report
reportgenerator -reports:"coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html

# Open the report
start coveragereport/index.html
### Test Coverage Results

- **Line Coverage**: 97.8% (356/364 lines)
- **Branch Coverage**: 80.4% (37/46 branches)
- **Method Coverage**: 100% (73/73 methods)

### Test Types Included

**Unit Tests**
- Command/Query handlers (`CommandHandlerTests.cs`, `QueryHandlerTests.cs`)
- Domain events and models
- Repository logic (`RepositoryTests.cs`)

**Integration Tests**
- End-to-end API tests (`PostControllerIntegrationTests.cs`)
- Database integration with in-memory test database
- Full request/response cycle validation

---

##  Technology Stack

### Core Framework
- **.NET 8** - Latest LTS framework
- **ASP.NET Core Web API** - REST API framework
- **C# 12** - Programming language

### Persistence
- **Entity Framework Core 8.0** - ORM for SQL Server
- **SQL Server 2022** - Relational database
- **In-Memory Database** - For integration testing

### Patterns & Libraries
- **MediatR 12.2** - CQRS implementation (Command/Query handlers)
- **Event Sourcing** - Custom implementation with Event Store
- **Hexagonal Architecture** - Ports and Adapters pattern

### API & Documentation
- **Swagger/OpenAPI** (Swashbuckle.AspNetCore 6.6.2) - API documentation
- **JSON** - Primary content type (extensible to XML)

### Testing
- **xUnit** - Testing framework
- **FluentAssertions 8.7.1** - Fluent assertion library
- **Moq 4.20.72** - Mocking framework
- **Coverlet** - Code coverage tool

### DevOps
- **Docker** - Containerization
- **Docker Compose** - Multi-container orchestration

---

##  Future Enhancements

- [ ] XML content negotiation support
- [ ] Input validation with FluentValidation
- [ ] Global error handling middleware
- [ ] Logging with Serilog
- [ ] Authentication & Authorization (JWT)
- [ ] Pagination for list endpoints
- [ ] Update and Delete operations
- [ ] API versioning
- [ ] Rate limiting

---

##  Quick Reference

### Common Commands# Docker
docker compose up --build          # Start with Docker
docker compose down                # Stop containers

# Local Development  

dotnet build     

dotnet run                        



# Database

### Default URLs
- Local API: http://localhost:5108
- Local Swagger: http://localhost:5108/swagger
- Docker API: http://localhost:8080
- Docker Swagger: http://localhost:8080/swagger

### Sample Author IDs (Seeded)
- John Doe: `11111111-1111-1111-1111-111111111111`
- Jane Smith: `22222222-2222-2222-2222-222222222222`
