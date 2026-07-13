# dotnet-library-manager-api

REST API for managing and querying books, built with ASP.NET Core as part of the Level 03 C# track.

## About

The project exposes a CRUD API for books using an in-memory repository seeded with Bogus data at application startup. The list endpoint supports filtering, sorting, and pagination through query parameters, and pagination links preserve the active filters and sorting options.

## Technologies

- .NET 10
- ASP.NET Core
- Swagger / OpenAPI
- Bogus

## Structure

```text
src/LibraryManager/
  Common/
    Controllers/
    Criteria/
    Dtos/
    Exceptions/
    Mappers/
    Middleware/
    Normalization/
    Sorting/
    Validation/
  Features/
    Books/
      Constants/
      Controllers/
      Criteria/
      Dtos/
      Mappers/
      Models/
      Querying/
      Repositories/
      Seeders/
      Services/
      Sorting/
      Validation/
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

| Method | Path | Description |
| --- | --- | --- |
| `GET` | `/api/books` | Lists books with optional filters, sorting, and pagination. |
| `GET` | `/api/books/{id}` | Gets a book by ID. |
| `POST` | `/api/books` | Creates a book. |
| `PUT` | `/api/books/{id}` | Replaces a book. |
| `PATCH` | `/api/books/{id}` | Partially updates a book. |
| `DELETE` | `/api/books/{id}` | Deletes a book. |

## List Query Parameters

| Name | Description | Default |
| --- | --- | --- |
| `title` | Filters by title text. | - |
| `author` | Filters by author text. | - |
| `genres` | Filters by one or more book genres. Repeat the parameter for multiple genres. | - |
| `minPrice` / `maxPrice` | Filters by price range. | - |
| `minStock` / `maxStock` | Filters by stock range. | - |
| `createdAfter` / `createdBefore` | Filters by creation date range. Use ISO 8601 date/time values. | - |
| `updatedAfter` / `updatedBefore` | Filters by update date range. Use ISO 8601 date/time values. | - |
| `sortField` | Sorts by `Title`, `Author`, `Genre`, `Price`, `Stock`, `CreatedAt`, or `UpdatedAt`. | `CreatedAt` |
| `sortDirection` | Sorts by `Asc` or `Desc`. | `Desc` |
| `page` | Page number. | `1` |
| `pageSize` | Number of items per page. Accepted range: `1` to `100`. | `10` |

## Request Bodies

`POST /api/books` and `PUT /api/books/{id}` use the same full book body:

| Name | Type | Rules |
| --- | --- | --- |
| `title` | `string` | Required. Length must be between `2` and `120` characters. |
| `author` | `string` | Required. Length must be between `2` and `120` characters. |
| `genre` | `string` | Required. Must be a valid book genre name. |
| `price` | `decimal` | Required. Must be non-negative. |
| `stock` | `integer` | Required. Must be non-negative. |

`PATCH /api/books/{id}` accepts a partial book body with the same fields, but every field is optional. Omitted or `null` fields are not changed.

Valid book genres:

```text
Biography, Autobiography, Memoir, Business, Entrepreneurship, Economics,
Finance, Children, MiddleGrade, PictureBook, YoungAdult, Education,
Textbook, Reference, Fiction, Adventure, Classics, Fantasy,
HistoricalFiction, Horror, LiteraryFiction, Mystery, Romance,
ScienceFiction, Thriller, Dystopian, GraphicNovel, NonFiction, Essays,
History, Philosophy, Poetry, Religion, Science, SelfHelp, Psychology,
Sociology, Technology, Art, Cooking, Health, Music, Sports, Travel
```

## Request Examples

List books:

```bash
curl "http://localhost:5281/api/books"
```

Filter by title:

```bash
curl "http://localhost:5281/api/books?title=clean"
```

Filter by author:

```bash
curl "http://localhost:5281/api/books?author=martin"
```

Filter by multiple genres:

```bash
curl "http://localhost:5281/api/books?genres=Fiction&genres=Technology"
```

Filter by minimum and maximum price:

```bash
curl "http://localhost:5281/api/books?minPrice=50&maxPrice=200"
```

Sort by price in ascending order:

```bash
curl "http://localhost:5281/api/books?sortField=Price&sortDirection=Asc"
```

Paginate results:

```bash
curl "http://localhost:5281/api/books?page=2&pageSize=5"
```

Combine filtering, sorting, and pagination:

```bash
curl "http://localhost:5281/api/books?title=clean&sortField=Price&sortDirection=Desc&page=1&pageSize=5"
```

Filter by date range:

```bash
curl "http://localhost:5281/api/books?createdAfter=2026-01-01T00:00:00Z&createdBefore=2026-12-31T23:59:59Z"
```

Get a book by ID:

```bash
curl "http://localhost:5281/api/books/{id}"
```

Create a book:

```bash
curl -X POST "http://localhost:5281/api/books" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Architecture",
    "author": "Robert C. Martin",
    "genre": "Technology",
    "price": 120.50,
    "stock": 15
  }'
```

Replace a book:

```bash
curl -X PUT "http://localhost:5281/api/books/{id}" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Architecture",
    "author": "Robert C. Martin",
    "genre": "Technology",
    "price": 130.00,
    "stock": 10
  }'
```

Partially update a book:

```bash
curl -X PATCH "http://localhost:5281/api/books/{id}" \
  -H "Content-Type: application/json" \
  -d '{
    "price": 99.90,
    "stock": 20
  }'
```

Delete a book:

```bash
curl -X DELETE "http://localhost:5281/api/books/{id}"
```

## Response Format

The list endpoint returns a resource collection with pagination metadata and links:

```json
{
  "data": [
    {
      "type": "book",
      "id": "00000000-0000-0000-0000-000000000000",
      "attributes": {
        "title": "Example Book",
        "author": "Example Author",
        "genre": {
          "id": 1000,
          "name": "Fiction"
        },
        "price": 99.9,
        "stock": 25,
        "createdAt": "2026-07-09T00:00:00+00:00",
        "updatedAt": "2026-07-09T00:00:00+00:00"
      }
    }
  ],
  "meta": {
    "page": 1,
    "pageSize": 5,
    "totalItems": 12,
    "totalPages": 3,
    "hasNextPage": true,
    "hasPreviousPage": false
  },
  "links": {
    "self": "/api/books?title=clean&sortField=Price&sortDirection=Desc&page=1&pageSize=5",
    "first": "/api/books?title=clean&sortField=Price&sortDirection=Desc&page=1&pageSize=5",
    "last": "/api/books?title=clean&sortField=Price&sortDirection=Desc&page=3&pageSize=5",
    "next": "/api/books?title=clean&sortField=Price&sortDirection=Desc&page=2&pageSize=5",
    "prev": null
  }
}
```

Single-book endpoints return one resource object:

```json
{
  "type": "book",
  "id": "00000000-0000-0000-0000-000000000000",
  "attributes": {
    "title": "Example Book",
    "author": "Example Author",
    "genre": {
      "id": 1000,
      "name": "Fiction"
    },
    "price": 99.9,
    "stock": 25,
    "createdAt": "2026-07-09T00:00:00+00:00",
    "updatedAt": "2026-07-09T00:00:00+00:00"
  }
}
```

## Error Handling

- Invalid request bodies and invalid query parameters return `400 Bad Request`.
- Duplicate books with the same title and author return `409 Conflict`.
- Missing books return `404 Not Found`.
- Successful deletes return `204 No Content`.

## Notes

- Books are generated in memory when the application starts.
- Book IDs change every time the application restarts.
- The repository uses a local list, with no database.
- Filtering, sorting, and pagination logic is centralized in `BookListQueryProcessor`.
- Pagination links preserve active filters and sorting options, replacing only `page` and `pageSize`.
- Empty list results report `totalPages` as `1`.
