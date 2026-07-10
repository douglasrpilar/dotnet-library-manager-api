using System.Collections.Generic;
using System.Linq;
using Bogus;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Seeders;

public static class BookSeeder
{
    public static List<Book> Generate(int quantity)
    {
        var faker = new Faker();

        return Enumerable
            .Range(0, quantity)
            .Select(_ => Book.Create(new BookCreateInput
            {
                Title = faker.Commerce.ProductName(),
                Author = faker.Name.FullName(),
                Genre = faker.PickRandom<BookGenre>(),
                Price = faker.Random.Decimal(19.90m, 299.90m),
                Stock = faker.Random.Int(0, 500)
            }))
            .ToList();
    }
}
