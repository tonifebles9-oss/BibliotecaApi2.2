using Microsoft.EntityFrameworkCore;
using BibliotecaApi2.Data;
using BibliotecaApi2.Modules.Books;

var builder = WebApplication.CreateBuilder(args);

// =====================
// 🔧 CONTROLADOR
// =====================
builder.Services.AddControllers();

// =====================
// 📚 MÓDULO BOOKS
// =====================
builder.Services.AddBooksModule();

// =====================
// 🗄️ CONEXIÓN A POSTGRESQL (CORREGIDO)
// =====================
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new Exception("❌ No se encontró 'PostgresConnection' en appsettings.json");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// =====================
// 📘 SWAGGER
// =====================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// =====================
// 📘 SWAGGER UI
// =====================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();