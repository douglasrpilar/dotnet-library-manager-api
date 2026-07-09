using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManager.Features.Books.Models;

public class Book
{
    [Required]
    public required Guid Id { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 2)]
    public required string Title { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 2)]
    public required string Author { get; set; }

    [Required]
    [EnumDataType(typeof(BookGenre))]
    public required BookGenre Genre { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public required decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public required int Stock { get; set; }

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public void MarkAsUpdated() => UpdatedAt = DateTimeOffset.UtcNow;
}
