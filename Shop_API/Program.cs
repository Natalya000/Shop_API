using Microsoft.EntityFrameworkCore;
using Shop_API.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация контекста
builder.Services.AddDbContext<ShopDbContext>(option => option.UseSqlServer("" +
    "Server=DESKTOP-MJQF25J\\SQLEXPRESS;Database=shop_db;TrustServerCertificate=true;Trusted_Connection=true"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
