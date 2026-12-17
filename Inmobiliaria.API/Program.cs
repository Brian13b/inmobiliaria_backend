using Inmobiliaria.API.Data;
using Inmobiliaria.Domain.Interfaces;
using Inmobiliaria.Infrastructure.Data;
using Inmobiliaria.Infrastructure.Repositories;
using Inmobiliaria.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Inmobiliaria.API.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPropiedadRepository, PropiedadRepository>(); 
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();

// Caché en memoria del listado y compresión de las respuestas (Brotli/Gzip)
builder.Services.AddMemoryCache();
builder.Services.AddScoped<InvalidarListadoFilter>();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IFotoService, CloudinaryService>();

// CORS: solo el sitio de producción (y localhost para desarrollo).
// Para sumar otros orígenes (por ejemplo una vista previa de Vercel) usar la variable de entorno
// Cors__AllowedOrigins__0, Cors__AllowedOrigins__1, ...
var origenesPermitidos = new[]
{
    "https://www.inmobiliariabottazzi.com.ar",
    "https://inmobiliariabottazzi.com.ar",
    "http://localhost:5173",
    "http://localhost:4173"
}.Concat(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>())
 .ToArray();

builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", app =>
    {
        app.WithOrigins(origenesPermitidos)
           .AllowAnyHeader()
           .AllowAnyMethod();
    });
});

// Railway pasa el tráfico por un proxy: se usa la IP real del visitante para limitar intentos.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Límites por IP: login (fuerza bruta) y envío de mensajes (spam).
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    static RateLimitPartition<string> PorIp(HttpContext ctx, int permisos, TimeSpan ventana) =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permisos, Window = ventana, QueueLimit = 0 });

    options.AddPolicy("login", ctx => PorIp(ctx, 10, TimeSpan.FromMinutes(5)));
    options.AddPolicy("mensajes", ctx => PorIp(ctx, 5, TimeSpan.FromMinutes(10)));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseForwardedHeaders();

app.UseResponseCompression();

app.UseCors("NuevaPolitica");

app.UseRateLimiter();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "La Inmobiliaria API está corriendo");

app.MapGet("/health", () => Results.Ok("Healthy"));

_ = Task.Run(async () =>
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        await DbSeeder.SeedAsync(context);
        await SlugMigracion.NormalizarAsync(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en el Seeder: {ex.Message}");
    }
});

app.Run();