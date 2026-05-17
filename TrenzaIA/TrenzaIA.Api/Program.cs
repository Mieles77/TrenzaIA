using DotNetEnv;
using TrenzaIA.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables from .env file 
DotNetEnv.Env.Load();
builder.Configuration.AddEnvironmentVariables();

// Delegar la configuración de la Base de Datos a la capa de Infraestructura
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
