# dotnet-library-manager-api

REST API for managing and querying books, built with ASP.NET Core as part of the Level 03 C# track.

## About

The project exposes endpoints to list books and retrieve a book by ID. Data is generated in memory with Bogus, and the list endpoint supports filtering and sorting through query criteria.

## Technologies

- .NET 10
- ASP.NET Core
- Swagger / OpenAPI
- Bogus

## Structure

```text
src/LibraryManager/
  Common/
  Features/
    Books/
      Controllers/
      Criteria/
      Dtos/
      Models/
      Querying/
      Repositories/
      Seeders/
      Services/
      Sorting/
```

## Getting Started

Restore and build the project:

```bash
dotnet build src/LibraryManager/LibraryManager.csproj
```

Run the API:

```bash
dotnet run --project src/LibraryManager/LibraryManager.csproj
```

By default, the application runs at:

```text
http://localhost:5281
https://localhost:7265
```

In the development environment, Swagger documentation is available at:

```text
http://localhost:5281/swagger
```

## Endpoints

List books:

```http
GET /api/book
```

Get a book by ID:

```http
GET /api/book/{id}
```

## Query Examples

Filter by title:

```bash
curl "http://localhost:5281/api/book?Filter.Title=chair"
```

Filter by author:

```bash
curl "http://localhost:5281/api/book?Filter.Author=morar"
```

Filter by minimum and maximum price:

```bash
curl "http://localhost:5281/api/book?Filter.MinPrice=50&Filter.MaxPrice=200"
```

Sort by price in ascending order:

```bash
curl "http://localhost:5281/api/book?Sort.Field=Price&Sort.Direction=Asc"
```

Combine filtering and sorting:

```bash
curl "http://localhost:5281/api/book?Filter.Title=chair&Sort.Field=Price&Sort.Direction=Desc"
```

## Notes

- Books are generated in memory when the application starts.
- The repository uses a local list, with no database.
- Filtering and sorting logic is centralized in `BookQueryProcessor`.
