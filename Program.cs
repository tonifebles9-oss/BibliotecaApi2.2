using Microsoft.EntityFrameworkCore;
using BibliotecaApi2.Data;
using BibliotecaApi2.Modules.Books;
using BibliotecaApi2.Modules.Authors.Extensions;
using bibliotecaApi2.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// =====================
// CONTROLADORES
// =====================
builder.Services.AddControllers();

// =====================
// MÓDULOS
// =====================
builder.Services.AddBooksModule();
builder.Services.AddAuthorsModule();

// =====================
// CONEXIÓN A POSTGRESQL
// =====================
var connectionString = builder.Configuration
    .GetConnectionString("PostgresConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new Exception(
        "No se encontró 'PostgresConnection' en appsettings.json");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// =====================
// SWAGGER
// =====================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// =====================
// GLOBAL EXCEPTION MIDDLEWARE
// =====================
app.UseMiddleware<GlobalExceptionMiddleware>();

// =====================
// SWAGGER UI
// =====================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();