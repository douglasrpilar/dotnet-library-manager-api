using System;
using System.ComponentModel.DataAnnotations;
using LibraryManager.Features.Books.Constants;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Dtos.Requests;

public sealed record class BookPartialRequest
{
    [StringLength(BookValidationRules.TextMaxLength, MinimumLength = BookValidationRules.TextMinLength)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Title { get; init; }

    [StringLength(BookValidationRules.TextMaxLength, MinimumLength = BookValidationRules.TextMinLength)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Author { get; init; }

    [EnumDataType(typeof(BookGenre))]
    public BookGenre? Genre { get; init; }

    [Range(typeof(decimal), "0", BookValidationRules.MaxDecimalValue)]
    public decimal? Price { get; init; }

    [Range(0, int.MaxValue)]
    public int? Stock { get; init; }
}
