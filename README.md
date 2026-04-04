# Blockchain Web API
This project is a .NET Web API that fetches blockchain data from BlockCypher APIs and stores the history in the database.

## Features
The app demonstrates a structured and maintainable approach to building Web APIs on .NET:
- DTO mapping
- Repository
- CQRS 
- CORS and HealthChecks
- Middleware exception handling
- Dependency injection
- Swagger

The project includes unit, functional and integration tests.
## API Endpoints
**Fetch blockchain data:**

`POST /api/blockchain/{blockchain}/fetch`


**Get blockchain history data:**

`GET /api/blockchain/{blockchain}/history?page=1&pageSize=10`

Query parameters:
- page (optional, default = 1)
- pageSize (optional, default = 10)

## Supported Blockchains
- ETH
- BTC
- BTC-TEST3
- DASH
- LTC

## Technologies and Packages Used
- .NET 8
- SQLite (EF Core)
- FluentValidation
- Serilog
- xUnit + Moq
- Docker

## Run With Docker
From the repository root:
```bash
docker build -t blockchain-api .
docker run -p 5000:8080 blockchain-api
```
Navigate to Swagger UI:
```text
http://localhost:5000/swagger
```

## Run Locally
From the BlockchainWebApi subfolder
```bash
dotnet run
```

Navigate to Swagger UI (check console output), typically:
```text
http://localhost:5236/swagger
```
