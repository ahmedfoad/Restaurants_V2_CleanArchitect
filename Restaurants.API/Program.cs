using Restaurants.API.Extention;
using Restaurants.API.Middlewares;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Seeders;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddPersentation();

var app = builder.Build();
await app.UsePersentation();
app.Run();
