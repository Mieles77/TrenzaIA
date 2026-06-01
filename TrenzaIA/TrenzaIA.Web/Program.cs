using TrenzaIA.Application.RedNeuronal;
using TrenzaIA.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ─── Servicios de la Red Neuronal ────────────────────────────────────────────
builder.Services.AddSingleton<IRendimientoRepository, RendimientoRepositoryInMemory>();
builder.Services.AddSingleton<IRedNeuronalService, RedNeuronalService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

// ══════════════════════════════════════════════════════════════════════════════
// ENDPOINTS: Red Neuronal - Análisis de Desventajas del Estudiante
// ══════════════════════════════════════════════════════════════════════════════

// ─── 1. Evaluar un subtema específico ────────────────────────────────────────
// GET /api/redneuronal/estudiante/{id}/subtema/{subtemaId}
app.MapGet("/api/redneuronal/estudiante/{estudianteId}/subtema/{subtemaId}",
    async (int estudianteId, int subtemaId, IRedNeuronalService redNeuronalService) =>
{
    try
    {
        var resultado = await redNeuronalService.EvaluarSubtemaAsync(estudianteId, subtemaId);
        return Results.Ok(resultado);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al evaluar subtema: {ex.Message}");
    }
})
.WithName("EvaluarSubtema")
.WithDescription("Evalúa el rendimiento de un estudiante en un subtema específico usando la red neuronal.")
.WithTags("Red Neuronal")
.WithOpenApi();

// ─── 2. Analizar TODAS las desventajas del estudiante ────────────────────────
// GET /api/redneuronal/estudiante/{id}/desventajas
app.MapGet("/api/redneuronal/estudiante/{estudianteId}/desventajas",
    async (int estudianteId, IRedNeuronalService redNeuronalService) =>
{
    try
    {
        var analisis = await redNeuronalService.AnalizarDesventajasAsync(estudianteId);
        return Results.Ok(analisis);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al analizar desventajas: {ex.Message}");
    }
})
.WithName("AnalizarDesventajas")
.WithDescription("Analiza todos los subtemas del estudiante e identifica sus desventajas usando la red neuronal. " +
                  "Retorna los subtemas ordenados de mayor a menor desventaja.")
.WithTags("Red Neuronal")
.WithOpenApi();

// ─── 3. Analizar desventajas por materia específica ──────────────────────────
// GET /api/redneuronal/estudiante/{id}/materia/{materiaId}/desventajas
app.MapGet("/api/redneuronal/estudiante/{estudianteId}/materia/{materiaId}/desventajas",
    async (int estudianteId, int materiaId, IRedNeuronalService redNeuronalService) =>
{
    try
    {
        var analisis = await redNeuronalService.AnalizarDesventajasPorMateriaAsync(estudianteId, materiaId);
        return Results.Ok(analisis);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al analizar desventajas por materia: {ex.Message}");
    }
})
.WithName("AnalizarDesventajasPorMateria")
.WithDescription("Analiza los subtemas de una materia específica e identifica las desventajas del estudiante.")
.WithTags("Red Neuronal")
.WithOpenApi();

// ─── 4. Obtener solo las desventajas principales (Top N) ────────────────────
// GET /api/redneuronal/estudiante/{id}/desventajas/top/{cantidad}
app.MapGet("/api/redneuronal/estudiante/{estudianteId}/desventajas/top/{cantidad}",
    async (int estudianteId, int cantidad, IRedNeuronalService redNeuronalService) =>
{
    try
    {
        var analisis = await redNeuronalService.AnalizarDesventajasAsync(estudianteId);

        var topDesventajas = new
        {
            analisis.EstudianteId,
            analisis.NombreEstudiante,
            analisis.FechaAnalisis,
            TopDesventajas = analisis.SubtemasAnalizados
                .Where(s => s.EsDesventaja)
                .Take(cantidad)
                .ToList(),
            TotalDesventajasDetectadas = analisis.Desventajas.Count,
            analisis.Resumen
        };

        return Results.Ok(topDesventajas);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al obtener top desventajas: {ex.Message}");
    }
})
.WithName("TopDesventajas")
.WithDescription("Obtiene las N principales desventajas del estudiante, ordenadas de mayor a menor.")
.WithTags("Red Neuronal")
.WithOpenApi();

// ─── 5. Comparar rendimiento de un estudiante entre todas las materias ──────
// GET /api/redneuronal/estudiante/{id}/resumen-materias
app.MapGet("/api/redneuronal/estudiante/{estudianteId}/resumen-materias",
    async (int estudianteId, IRedNeuronalService redNeuronalService, IRendimientoRepository rendimientoRepo) =>
{
    try
    {
        var analisis = await redNeuronalService.AnalizarDesventajasAsync(estudianteId);

        var resumenPorMateria = analisis.SubtemasAnalizados
            .GroupBy(s => s.NombreMateria)
            .Select(g => new
            {
                Materia = g.Key,
                PromedioDesventaja = Math.Round(g.Average(s => s.PuntajeDesventaja), 4),
                NivelPromedio = ClasificarNivelMateria(g.Average(s => s.PuntajeDesventaja)),
                SubtemasConDesventaja = g.Count(s => s.EsDesventaja),
                TotalSubtemas = g.Count(),
                PeorSubtema = g.OrderByDescending(s => s.PuntajeDesventaja).First().NombreSubtema,
                MejorSubtema = g.OrderBy(s => s.PuntajeDesventaja).First().NombreSubtema,
            })
            .OrderByDescending(m => m.PromedioDesventaja)
            .ToList();

        return Results.Ok(new
        {
            analisis.EstudianteId,
            analisis.NombreEstudiante,
            analisis.FechaAnalisis,
            ResumenPorMateria = resumenPorMateria,
            MateriaConMayorDesventaja = resumenPorMateria.FirstOrDefault()?.Materia ?? "N/A",
            MateriaConMenorDesventaja = resumenPorMateria.LastOrDefault()?.Materia ?? "N/A",
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al generar resumen: {ex.Message}");
    }
})
.WithName("ResumenMaterias")
.WithDescription("Genera un resumen comparativo de todas las materias del estudiante, indicando cuál es su mayor fortaleza y mayor debilidad.")
.WithTags("Red Neuronal")
.WithOpenApi();

app.Run();

// ─── Helper local ────────────────────────────────────────────────────────────

static string ClasificarNivelMateria(double promDesventaja) => promDesventaja switch
{
    >= 0.75 => "Crítico",
    >= 0.55 => "Bajo",
    >= 0.40 => "Intermedio",
    >= 0.20 => "Bueno",
    _ => "Excelente"
};
