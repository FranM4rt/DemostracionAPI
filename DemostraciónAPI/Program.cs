using DemostraciónAPI.Entities;
using DemostraciónAPI.Repositories;
using DemostraciónAPI.Services;
using DemostraciónAPI.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configuración del DBContext con SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro de repositorios
builder.Services.AddScoped<IRepository<Categoria>, CategoriaRepository>();
builder.Services.AddScoped<IRepository<Producto>, ProductoRepository>();

// Registro de servicios
builder.Services.AddScoped<IService<Categoria, CategoriaDto>, CategoriaService>();
builder.Services.AddScoped<IService<Producto, ProductoDto>, ProductoService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
