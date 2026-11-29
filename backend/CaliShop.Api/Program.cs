
using CaliShop.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Registriamo i Controller
builder.Services.AddControllers();

// Registriamo ProductService nella Dependency Injection
builder.Services.AddSingleton<ProductService>();

// Registriamo OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Attiviamo OpenAPI in sviluppo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Colleghiamo i Controller
app.MapControllers();

// Avviamo il server
app.Run();
