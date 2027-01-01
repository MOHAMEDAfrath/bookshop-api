using BookshopApi.Books;
using BookshopApi.Data;
using BookshopApi.Orders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BookshopDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Bookshop")));

builder.Services.AddScoped<OrderEmailSender>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<BookshopDb>().Database.EnsureCreatedAsync();
}

app.MapBooks();

await app.RunAsync();
