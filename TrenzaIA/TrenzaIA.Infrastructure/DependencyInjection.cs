using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrenzaIA.Infrastructure.Persistencia;

namespace TrenzaIA.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            /* ────────────────────────────────────────────────────────────────────────────────
            // CÓDIGO ANTERIOR COMENTADO PARA CONSERVACIÓN DE HISTORIAL (Forzaba PROTOCOLO TCP Plano)
            var dbHost = configuration["DB_HOST"];
            var dbPort = configuration["DB_PORT"] ?? "1521";
            var dbService = configuration["DB_SERVICE_NAME"];
            var dbUser = configuration["DB_USER"];
            var dbPassword = configuration["DB_PASSWORD"];

            string connectionString;
            if (!string.IsNullOrEmpty(dbHost) && !string.IsNullOrEmpty(dbService) && !string.IsNullOrEmpty(dbUser))
            {
                connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={dbHost})(PORT={dbPort}))(CONNECT_DATA=(SERVICE_NAME={dbService})));User Id={dbUser};Password={dbPassword};";
            }
            else
            {
                connectionString = configuration.GetConnectionString("OracleConnection")
                    ?? "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=root;Password=oracle;";
            }
            ──────────────────────────────────────────────────────────────────────────────── */

            // 🚀 NUEVA LÓGICA DE CONEXIÓN ROBUSTA (Soporta TLS Nativo para Oracle Cloud en Bogotá)
            // Primero busca la variable de entorno completa del .env, luego en appsettings.json, y si no, usa el fallback local.
            string connectionString = configuration["DATABASE_URL"] 
                ?? configuration.GetConnectionString("OracleConnection")
                ?? configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=root;Password=oracle;";

            services.AddDbContext<TrenzaIADbContext>(options =>
                options.UseOracle(connectionString, b => b.MigrationsAssembly(typeof(TrenzaIADbContext).Assembly.FullName)));

            return services;
        }
    }
}