using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using LibraryManager.Features.Books.Querying;
using LibraryManager.Features.Books.Repositories;
using LibraryManager.Features.Books.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra o suporte a controllers na aplicação.
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddSwaggerGen();
builder.Services.AddRouting(option => option.LowercaseUrls = true);
builder.Services.AddSingleton<BookRepository>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<BookQueryProcessor>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
