using Microsoft.EntityFrameworkCore;
using ProductService.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
// Configurar la conexión a SQLite (se creará un archivo llamado productos.db)
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite("Data Source=productos.db"));

var app = builder.Build();
// 1. Quitamos el "if" y agregamos las dos líneas de Swashbuckle (Swagger)

// Agrega estas dos líneas clave:
app.UseDefaultFiles(); // Busca automáticamente un archivo 'index.html'
app.UseStaticFiles();  // Permite servir archivos HTML, CSS, JS desde wwwroot

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API de Productos V1");
    c.RoutePrefix = "swagger"; // Esto hace que la URL sea /swagger
});

// 2. COMENTAMOS esta línea (ponle las dos diagonales // al principio)
// app.UseHttpsRedirection(); 

app.UseAuthorization();

app.MapControllers();

app.Run();
