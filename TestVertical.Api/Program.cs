using Microsoft.EntityFrameworkCore;
using TestVertical.Core.Interfaces;
using TestVertical.Core.Services; // <-- Asegúrate de que este using esté aquí
using TestVertical.Infrastructure;
using TestVertical.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN DE SERVICIOS (El almacén de herramientas)

// Soporte para los controladores de la API (en la carpeta Controllers)
builder.Services.AddControllers();

// Soporte nativo de .NET para la documentación automática con OpenAPI
builder.Services.AddOpenApi();

// Extraer la cadena de conexión desde el archivo appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar el ORM (Entity Framework Core) configurado para usar PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Registrar nuestro Repositorio de Usuarios usando ciclo de vida Scoped
builder.Services.AddScoped<IUserRepository, UserRepository>();

// ¡AQUÍ ESTÁ!: Registrar nuestro Servicio de Lógica de Negocio
builder.Services.AddScoped<IUserService, UserService>();


var app = builder.Build(); // <--- Aquí termina la configuración de servicios


// 2. PIPELINE DE PETICIONES HTTP (Las reglas del juego)

// Si estamos en entorno de desarrollo, habilitamos el endpoint de OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Forzar la redirección automática a HTTPS seguro
app.UseHttpsRedirection();

// Habilitar el middleware de autorización (por si usas tokens/roles en el futuro)
app.UseAuthorization();

// Escanear y mapear las rutas HTTP hacia tus controladores
app.MapControllers();

// Encender el servidor
app.Run();