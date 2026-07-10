using System;
using System.ComponentModel.DataAnnotations;
using LibraryManager.Features.Books.Constants;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Dtos.Requests;

public sealed record class BookUpdateRequest
{
    [Required]
    [StringLength(BookValidationRules.TextMaxLength, MinimumLength = BookValidationRules.TextMinLength)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public required string Title { get; init; }

    [Required]
    [StringLength(BookValidationRules.TextMaxLength, MinimumLength = BookValidationRules.TextMinLength)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public required string Author { get; init; }

    [Required]
    [EnumDataType(typeof(BookGenre))]
    public required BookGenre Genre { get; init; }

    [Required]
    [Range(typeof(decimal), "0", BookValidationRules.MaxDecimalValue)]
    public required decimal Price { get; init; }

    [Required]
    [Range(0, int.MaxValue)]
    public required int Stock { get; init; }
}
