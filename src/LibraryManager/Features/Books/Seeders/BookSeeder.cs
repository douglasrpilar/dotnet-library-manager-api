using System;
using System.Collections.Generic;
using Bogus;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Seeders;

public static class BookSeeder
{
    public static List<Book> Generate(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
        }

        var faker = new Faker();
        var books = new List<Book>(capacity: quantity);
        var uniquenessKeys = new HashSet<BookUniquenessKey>();

        while (books.Count < quantity)
        {
            var input = new BookFullInput
            {
                Title = faker.Commerce.ProductName(),
                Author = faker.Name.FullName(),
                Genre = faker.PickRandom<BookGenre>(),
                Price = faker.Random.Decimal(0, 1000.0m),
                Stock = faker.Random.Int(0, 500)
            };

            BookFullWriteInput writeInput = BookFullWriteInput.Create(input);

            if (uniquenessKeys.Add(writeInput.UniquenessKey))
            {
                books.Add(Book.Create(writeInput));
            }
        }

        return books;
    }
}
