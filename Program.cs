using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestApi.Datos;
using RestApi.Negocio;
using RestApi.Negocios;
using RestApi.Web;
using Restaurante.Datos;
using Restaurante.Entidades;
using System.Text;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Configuración de CORS para Angular (local y Netlify)
builder.Services.AddCors(o =>
    o.AddPolicy("Angular", p => p
        .SetIsOriginAllowed(origin =>
        {
            var host = new Uri(origin).Host;
            return host == "localhost" || host.EndsWith(".netlify.app");
        })
        .AllowAnyHeader()
        .AllowAnyMethod()));

// AGREGAR ESTAS DOS LÍNEAS PARA SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var cn = builder.Configuration
    .GetConnectionString("Restaurante");

builder.Services.AddDbContext<RestauranteContext>(o => o
    .UseSqlServer(cn)
    .LogTo(Console.WriteLine,
       new[] { DbLoggerCategory.Database.Command.Name },
       LogLevel.Information));

// 1. Registrar las capas (una línea por clase)
builder.Services.AddScoped<IMesaRepositorio, MesaRepositorio>();
builder.Services.AddScoped<MesaServicio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<UsuarioServicio>();

builder.Services.AddScoped<ProductoRepositorio>();
builder.Services.AddScoped<ProductoServicio>();
builder.Services.AddScoped<PlatoRepositorio>();
builder.Services.AddScoped<PlatoServicio>();
builder.Services.AddScoped<CategoriaRepositorio>();
builder.Services.AddScoped<CategoriaServicio>();

// NUEVO: repositorio y servicio de pedidos
builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
builder.Services.AddScoped<PedidoServicio>();

// NUEVO: los servicios del login
builder.Services.AddScoped<TokenServicio>();
builder.Services.AddScoped<AuthServicio>();

//nuevo: repositorio y servicio de reportes 
builder.Services.AddScoped<IReporteRepositorio, ReporteRepositorio>();
builder.Services.AddScoped<ReporteServicio>();
// NUEVO: autenticación JWT
var jwt = builder.Configuration.GetSection("Jwt");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;

        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

// NUEVO: políticas de autorización por roles
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("SoloAdmin",
        p => p.RequireRole(Roles.Administrador))
    .AddPolicy("Personal",
        p => p.RequireRole(Roles.Administrador, Roles.Mesero, Roles.Cocina))
    .AddPolicy("Mesero",
        p => p.RequireRole(Roles.Mesero))
    .AddPolicy("Cocina",
        p => p.RequireRole(Roles.Cocina));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("Angular");

app.UseAuthentication();
app.UseAuthorization();

// 2. Productos
app.MapGet("/productos", (ProductoServicio servicio) =>
    Results.Ok(servicio.ListarDisponibles()));

// 3. Cada módulo registra sus propias rutas
app.MapPlatoEndpoints();
app.MapCategoriaEndpoints();
app.MapMesaEndpoints();
app.MapUsuarioEndpoints();
app.MapAuthEndpoints();
app.MapPedidoEndpoints();   // NUEVO: rutas de pedidos
app.MapReporteEndpoints();

app.Run();