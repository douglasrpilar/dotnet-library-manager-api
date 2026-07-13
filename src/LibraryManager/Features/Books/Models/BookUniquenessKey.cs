namespace LibraryManager.Features.Books.Models;

public readonly record struct BookUniquenessKey(
    string Title,
    string Author);
