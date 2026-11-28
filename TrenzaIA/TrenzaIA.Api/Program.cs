using System.Text;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Application.RedNeuronal;
using TrenzaIA.Infrastructure;
using TrenzaIA.Infrastructure.Persistencia;
using TrenzaIA.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables from .env file (checking parent directories for EF migrations support)
if (System.IO.File.Exists(".env"))
{
    DotNetEnv.Env.Load();
}
else if (System.IO.File.Exists("../.env"))
{
    DotNetEnv.Env.Load("../.env");
}
else
{
    DotNetEnv.Env.TraversePath().Load();
}
builder.Configuration.AddEnvironmentVariables();

// Delegar la configuración de la Base de Datos a la capa de Infraestructura
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

// ── Repositorios & Servicios ──────────────────────────────────────────────────
builder.Services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ISubtemaRepository, SubtemaRepository>();
builder.Services.AddScoped<IMateriaRepository, MateriaRepository>();
builder.Services.AddScoped<IOpcionRepository, OpcionRepository>();
builder.Services.AddScoped<IPreguntaRepository, PreguntaRepository>();
builder.Services.AddScoped<IRespuestaEstudianteRepository, RespuestaEstudianteRepository>();
builder.Services.AddScoped<ISimulacroRepository, SimulacroRepository>();
builder.Services.AddScoped<ICarreraRepository, CarreraRepository>();
builder.Services.AddScoped<IRendimientoRepository, RendimientoRepository>();
builder.Services.AddScoped<IRedNeuronalService, RedNeuronalService>();

// ── JWT Authentication ─────────────────────────────────────────────────────────
var jwtSecret =
    builder.Configuration["JWT_SECRET"]
    ?? throw new InvalidOperationException("JWT_SECRET is not set");
var jwtIssuer = builder.Configuration["JWT_ISSUER"] ?? "trenzaIAApi";
var jwtAudience = builder.Configuration["JWT_AUDIENCE"] ?? "trenzaIAClient";

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// ── CORS ─────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowWebClient",
        policy =>
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
    );
});

var app = builder.Build();

// ── Migración Automática de Base de Datos ─────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<TrenzaIADbContext>();
        context.Database.Migrate();
        Console.WriteLine("✅ Migraciones aplicadas correctamente en Oracle.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "❌ Error al aplicar las migraciones de la base de datos.");
        throw; // Detiene el arranque si la BD no se pudo migrar
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}

app.UseCors("AllowWebClient");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
