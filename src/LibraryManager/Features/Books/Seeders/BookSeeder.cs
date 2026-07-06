using System;
using System.Collections.Generic;
using Bogus;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Seeders;

public static class BookSeeder
{
    public static List<Book> Generate(int quantity)
    {
        var faker = new Faker<Book>()
            .RuleFor(book => book.Id, faker => Guid.NewGuid())
            .RuleFor(book => book.Title, faker => faker.Commerce.ProductName())
            .RuleFor(book => book.Author, faker => faker.Name.FullName())
            .RuleFor(book => book.Genre, faker => faker.PickRandom<BookGenre>())
            .RuleFor(book => book.Price, faker => faker.Random.Decimal(19.90m, 299.90m))
            .RuleFor(book => book.Stock, faker => faker.Random.Int(0, 500))
            .RuleFor(book => book.CreatedAt, faker => faker.Date.PastOffset(2))
            .RuleFor(book => book.UpdatedAt, (_, book) => book.CreatedAt);

        return faker.Generate(quantity);
    }
}
