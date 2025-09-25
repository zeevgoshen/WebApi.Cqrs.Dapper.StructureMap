# WebApi.Cqrs.Dapper.StructureMap

A minimal Web API 2 project targeting .NET Framework 4.7 demonstrating:
- CQRS with MediatR
- Dapper calling **stored procedures**
- FluentValidation with automatic Web API integration
- StructureMap for DI

## Prerequisites
- Visual Studio 2017/2019/2022
- SQL Server (Express or higher)
- NuGet package restore enabled

## Setup
1. Open `WebApi.Cqrs.Dapper.StructureMap.sln` in Visual Studio.
2. Restore NuGet packages (automatic on open or right-click the solution -> Restore NuGet Packages).
3. Run the database script:
   - Open SSMS
   - Execute `SQL/CustomerDb.sql`
4. Update `Web.config` connection string if needed (default points to `localhost`, DB `CustomerDb`).
5. Press **F5**.

## Endpoints
- `POST /api/customers` — create a customer
- `GET /api/customers/{id}` — fetch a customer by id

## Example curl
Create:
```bash
curl -X POST "http://localhost:12345/api/customers" ^
     -H "Content-Type: application/json" ^
     -d "{ \"firstName\": \"John\", \"lastName\": \"Doe\", \"email\": \"john.doe@example.com\" }"
```
Get:
```bash
curl -X GET "http://localhost:12345/api/customers/1"
```

> Replace `12345` with the port Visual Studio assigns (IIS Express).

## Postman Collection
A ready-to-import Postman collection is included: `CustomerApi.postman_collection.json`.
- Import it in Postman (File → Import).
- Update the port in the request URLs if needed.

## Notes
- FluentValidation is wired into the Web API pipeline via `FluentValidationModelValidatorProvider.Configure(config)` in `WebApiConfig.cs`.
- StructureMap scans and registers MediatR handlers and validators automatically.
