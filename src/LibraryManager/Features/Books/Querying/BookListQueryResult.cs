using System.Collections.Generic;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Querying;

public sealed record class BookListQueryResult(
    IReadOnlyList<BookSnapshot> Items,
    int TotalItems);
