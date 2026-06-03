using DotNetEnv;
using TrenzaIA.Infrastructure;
using TrenzaIA.Infrastructure.Repositories;
using TrenzaIA.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using TrenzaIA.Application.RedNeuronal;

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
var jwtSecret   = Environment.GetEnvironmentVariable("JWT_SECRET")   ?? throw new InvalidOperationException("JWT_SECRET is not set in .env");
var jwtIssuer   = Environment.GetEnvironmentVariable("JWT_ISSUER")   ?? "trenzaIAApi";
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "trenzaIAClient";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtIssuer,
            ValidAudience            = jwtAudience,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

builder.Services.AddAuthorization();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
// ── CORS ─────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebClient", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowWebClient");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
