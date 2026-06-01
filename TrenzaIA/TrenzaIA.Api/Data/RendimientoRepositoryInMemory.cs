using TrenzaIA.Application.RedNeuronal;
using TrenzaIA.Application.RedNeuronal.Modelos;

namespace TrenzaIA.Api.Data;

/// <summary>
/// Implementación del repositorio de rendimiento que utiliza datos en memoria.
/// 
/// NOTA: Esta implementación simula datos realistas de estudiantes para demostrar 
/// el funcionamiento de la red neuronal. Cuando se conecte Entity Framework Core 
/// con la base de datos Oracle, se debe reemplazar esta implementación por una que 
/// consulte las tablas RESPUESTAS_ESTUDIANTES, PREGUNTAS, SUBTEMAS, MATERIAS, etc.
/// </summary>
public class RendimientoRepositoryInMemory : IRendimientoRepository
{
    // ─── Datos de referencia (simulan las tablas de la BD) ────────────────────

    private static readonly Dictionary<int, (string Nombre, int MateriaId)> _subtemas = new()
    {
        // Matemáticas (MateriaId = 1)
        { 1, ("Álgebra Lineal", 1) },
        { 2, ("Ecuaciones Diferenciales", 1) },
        { 3, ("Cálculo Integral", 1) },
        { 4, ("Trigonometría", 1) },
        { 5, ("Estadística Descriptiva", 1) },

        // Ciencias Naturales (MateriaId = 2)
        { 6, ("Leyes de Newton", 2) },
        { 7, ("Termodinámica", 2) },
        { 8, ("Óptica", 2) },
        { 9, ("Electromagnetismo", 2) },
        { 10, ("Cinemática", 2) },

        // Lectura Crítica (MateriaId = 3)
        { 11, ("Comprensión Literal", 3) },
        { 12, ("Inferencia Textual", 3) },
        { 13, ("Análisis Argumentativo", 3) },
        { 14, ("Comprensión Global", 3) },

        // Sociales y Ciudadanas (MateriaId = 4)
        { 15, ("Geografía Política", 4) },
        { 16, ("Historia de Colombia", 4) },
        { 17, ("Constitución Política", 4) },
        { 18, ("Economía Básica", 4) },

        // Inglés (MateriaId = 5)
        { 19, ("Reading Comprehension", 5) },
        { 20, ("Grammar and Vocabulary", 5) },
        { 21, ("Listening Comprehension", 5) },
    };

    private static readonly Dictionary<int, string> _materias = new()
    {
        { 1, "Matemáticas" },
        { 2, "Ciencias Naturales" },
        { 3, "Lectura Crítica" },
        { 4, "Sociales y Ciudadanas" },
        { 5, "Inglés" },
    };

    private static readonly Dictionary<int, string> _estudiantes = new()
    {
        { 1, "Carlos Pérez" },
        { 2, "María López" },
        { 3, "Juan García" },
    };

    // Datos simulados de rendimiento por (estudianteId, subtemaId)
    private static readonly Dictionary<(int, int), EntradaRendimientoSubtema> _rendimientos = new()
    {
        // ─── Carlos Pérez (Id=1): bueno en lectura, malo en matemáticas ──────

        // Matemáticas - Desventajas marcadas
        { (1, 1), new() { TotalPreguntas = 15, RespuestasCorrectas = 4, RespuestasIncorrectas = 11, PorcentajeAcierto = 0.27, TiempoPromedioRespuesta = 180, SimulacrosPresentados = 3 } },
        { (1, 2), new() { TotalPreguntas = 12, RespuestasCorrectas = 3, RespuestasIncorrectas = 9, PorcentajeAcierto = 0.25, TiempoPromedioRespuesta = 200, SimulacrosPresentados = 2 } },
        { (1, 3), new() { TotalPreguntas = 20, RespuestasCorrectas = 7, RespuestasIncorrectas = 13, PorcentajeAcierto = 0.35, TiempoPromedioRespuesta = 150, SimulacrosPresentados = 4 } },
        { (1, 4), new() { TotalPreguntas = 10, RespuestasCorrectas = 6, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.60, TiempoPromedioRespuesta = 90, SimulacrosPresentados = 2 } },
        { (1, 5), new() { TotalPreguntas = 8, RespuestasCorrectas = 5, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.63, TiempoPromedioRespuesta = 100, SimulacrosPresentados = 2 } },

        // Ciencias Naturales - Nivel intermedio
        { (1, 6), new() { TotalPreguntas = 18, RespuestasCorrectas = 10, RespuestasIncorrectas = 8, PorcentajeAcierto = 0.56, TiempoPromedioRespuesta = 120, SimulacrosPresentados = 3 } },
        { (1, 7), new() { TotalPreguntas = 14, RespuestasCorrectas = 5, RespuestasIncorrectas = 9, PorcentajeAcierto = 0.36, TiempoPromedioRespuesta = 160, SimulacrosPresentados = 3 } },
        { (1, 8), new() { TotalPreguntas = 10, RespuestasCorrectas = 7, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.70, TiempoPromedioRespuesta = 80, SimulacrosPresentados = 2 } },
        { (1, 9), new() { TotalPreguntas = 6, RespuestasCorrectas = 2, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.33, TiempoPromedioRespuesta = 190, SimulacrosPresentados = 1 } },
        { (1, 10), new() { TotalPreguntas = 12, RespuestasCorrectas = 8, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.67, TiempoPromedioRespuesta = 95, SimulacrosPresentados = 2 } },

        // Lectura Crítica - Fortaleza
        { (1, 11), new() { TotalPreguntas = 25, RespuestasCorrectas = 23, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.92, TiempoPromedioRespuesta = 45, SimulacrosPresentados = 5 } },
        { (1, 12), new() { TotalPreguntas = 20, RespuestasCorrectas = 17, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.85, TiempoPromedioRespuesta = 60, SimulacrosPresentados = 4 } },
        { (1, 13), new() { TotalPreguntas = 18, RespuestasCorrectas = 15, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.83, TiempoPromedioRespuesta = 70, SimulacrosPresentados = 4 } },
        { (1, 14), new() { TotalPreguntas = 22, RespuestasCorrectas = 19, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.86, TiempoPromedioRespuesta = 55, SimulacrosPresentados = 4 } },

        // Sociales - Bastante bien
        { (1, 15), new() { TotalPreguntas = 14, RespuestasCorrectas = 11, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.79, TiempoPromedioRespuesta = 75, SimulacrosPresentados = 3 } },
        { (1, 16), new() { TotalPreguntas = 16, RespuestasCorrectas = 12, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.75, TiempoPromedioRespuesta = 80, SimulacrosPresentados = 3 } },
        { (1, 17), new() { TotalPreguntas = 10, RespuestasCorrectas = 8, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.80, TiempoPromedioRespuesta = 70, SimulacrosPresentados = 2 } },
        { (1, 18), new() { TotalPreguntas = 8, RespuestasCorrectas = 5, RespuestasIncorrectas = 3, PorcentajeAcierto = 0.63, TiempoPromedioRespuesta = 110, SimulacrosPresentados = 2 } },

        // Inglés
        { (1, 19), new() { TotalPreguntas = 20, RespuestasCorrectas = 14, RespuestasIncorrectas = 6, PorcentajeAcierto = 0.70, TiempoPromedioRespuesta = 85, SimulacrosPresentados = 4 } },
        { (1, 20), new() { TotalPreguntas = 15, RespuestasCorrectas = 9, RespuestasIncorrectas = 6, PorcentajeAcierto = 0.60, TiempoPromedioRespuesta = 100, SimulacrosPresentados = 3 } },
        { (1, 21), new() { TotalPreguntas = 10, RespuestasCorrectas = 6, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.60, TiempoPromedioRespuesta = 95, SimulacrosPresentados = 2 } },

        // ─── María López (Id=2): buena en ciencias, mala en sociales ─────────

        // Matemáticas
        { (2, 1), new() { TotalPreguntas = 20, RespuestasCorrectas = 16, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.80, TiempoPromedioRespuesta = 70, SimulacrosPresentados = 4 } },
        { (2, 2), new() { TotalPreguntas = 18, RespuestasCorrectas = 14, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.78, TiempoPromedioRespuesta = 80, SimulacrosPresentados = 3 } },
        { (2, 3), new() { TotalPreguntas = 22, RespuestasCorrectas = 18, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.82, TiempoPromedioRespuesta = 65, SimulacrosPresentados = 4 } },
        { (2, 4), new() { TotalPreguntas = 15, RespuestasCorrectas = 13, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.87, TiempoPromedioRespuesta = 55, SimulacrosPresentados = 3 } },
        { (2, 5), new() { TotalPreguntas = 12, RespuestasCorrectas = 10, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.83, TiempoPromedioRespuesta = 60, SimulacrosPresentados = 2 } },

        // Ciencias Naturales - Fortaleza
        { (2, 6), new() { TotalPreguntas = 25, RespuestasCorrectas = 23, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.92, TiempoPromedioRespuesta = 40, SimulacrosPresentados = 5 } },
        { (2, 7), new() { TotalPreguntas = 20, RespuestasCorrectas = 19, RespuestasIncorrectas = 1, PorcentajeAcierto = 0.95, TiempoPromedioRespuesta = 35, SimulacrosPresentados = 4 } },
        { (2, 8), new() { TotalPreguntas = 18, RespuestasCorrectas = 16, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.89, TiempoPromedioRespuesta = 50, SimulacrosPresentados = 4 } },
        { (2, 9), new() { TotalPreguntas = 15, RespuestasCorrectas = 14, RespuestasIncorrectas = 1, PorcentajeAcierto = 0.93, TiempoPromedioRespuesta = 45, SimulacrosPresentados = 3 } },
        { (2, 10), new() { TotalPreguntas = 20, RespuestasCorrectas = 18, RespuestasIncorrectas = 2, PorcentajeAcierto = 0.90, TiempoPromedioRespuesta = 42, SimulacrosPresentados = 4 } },

        // Sociales - Desventajas marcadas
        { (2, 15), new() { TotalPreguntas = 10, RespuestasCorrectas = 3, RespuestasIncorrectas = 7, PorcentajeAcierto = 0.30, TiempoPromedioRespuesta = 170, SimulacrosPresentados = 2 } },
        { (2, 16), new() { TotalPreguntas = 12, RespuestasCorrectas = 2, RespuestasIncorrectas = 10, PorcentajeAcierto = 0.17, TiempoPromedioRespuesta = 200, SimulacrosPresentados = 2 } },
        { (2, 17), new() { TotalPreguntas = 8, RespuestasCorrectas = 3, RespuestasIncorrectas = 5, PorcentajeAcierto = 0.38, TiempoPromedioRespuesta = 150, SimulacrosPresentados = 1 } },
        { (2, 18), new() { TotalPreguntas = 6, RespuestasCorrectas = 1, RespuestasIncorrectas = 5, PorcentajeAcierto = 0.17, TiempoPromedioRespuesta = 190, SimulacrosPresentados = 1 } },

        // Lectura Crítica - Intermedio
        { (2, 11), new() { TotalPreguntas = 15, RespuestasCorrectas = 10, RespuestasIncorrectas = 5, PorcentajeAcierto = 0.67, TiempoPromedioRespuesta = 90, SimulacrosPresentados = 3 } },
        { (2, 12), new() { TotalPreguntas = 12, RespuestasCorrectas = 7, RespuestasIncorrectas = 5, PorcentajeAcierto = 0.58, TiempoPromedioRespuesta = 105, SimulacrosPresentados = 2 } },
        { (2, 13), new() { TotalPreguntas = 14, RespuestasCorrectas = 8, RespuestasIncorrectas = 6, PorcentajeAcierto = 0.57, TiempoPromedioRespuesta = 110, SimulacrosPresentados = 3 } },
        { (2, 14), new() { TotalPreguntas = 10, RespuestasCorrectas = 6, RespuestasIncorrectas = 4, PorcentajeAcierto = 0.60, TiempoPromedioRespuesta = 100, SimulacrosPresentados = 2 } },

        // Inglés - Intermedio-bajo
        { (2, 19), new() { TotalPreguntas = 15, RespuestasCorrectas = 8, RespuestasIncorrectas = 7, PorcentajeAcierto = 0.53, TiempoPromedioRespuesta = 120, SimulacrosPresentados = 3 } },
        { (2, 20), new() { TotalPreguntas = 12, RespuestasCorrectas = 5, RespuestasIncorrectas = 7, PorcentajeAcierto = 0.42, TiempoPromedioRespuesta = 140, SimulacrosPresentados = 2 } },
        { (2, 21), new() { TotalPreguntas = 8, RespuestasCorrectas = 3, RespuestasIncorrectas = 5, PorcentajeAcierto = 0.38, TiempoPromedioRespuesta = 160, SimulacrosPresentados = 1 } },
    };

    // ─── Implementación de la interfaz ───────────────────────────────────────

    public Task<EntradaRendimientoSubtema> ObtenerRendimientoSubtemaAsync(int estudianteId, int subtemaId)
    {
        if (_rendimientos.TryGetValue((estudianteId, subtemaId), out var rendimiento))
            return Task.FromResult(rendimiento);

        // Si no hay datos, retornar rendimiento vacío (la red neuronal lo penalizará)
        return Task.FromResult(new EntradaRendimientoSubtema
        {
            TotalPreguntas = 0,
            RespuestasCorrectas = 0,
            RespuestasIncorrectas = 0,
            PorcentajeAcierto = 0.0,
            TiempoPromedioRespuesta = 0,
            SimulacrosPresentados = 0
        });
    }

    public Task<InfoSubtema> ObtenerInfoSubtemaAsync(int subtemaId)
    {
        if (_subtemas.TryGetValue(subtemaId, out var info))
        {
            string materia = _materias.GetValueOrDefault(info.MateriaId, "Desconocida");
            return Task.FromResult(new InfoSubtema(subtemaId, info.Nombre, materia, info.MateriaId));
        }

        return Task.FromResult(new InfoSubtema(subtemaId, "Subtema Desconocido", "Materia Desconocida", 0));
    }

    public Task<List<int>> ObtenerTodosLosSubtemasDelEstudianteAsync(int estudianteId)
    {
        var subtemas = _rendimientos.Keys
            .Where(k => k.Item1 == estudianteId)
            .Select(k => k.Item2)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        return Task.FromResult(subtemas);
    }

    public Task<List<int>> ObtenerSubtemasPorMateriaAsync(int estudianteId, int materiaId)
    {
        var subtemasMateria = _subtemas
            .Where(s => s.Value.MateriaId == materiaId)
            .Select(s => s.Key)
            .ToHashSet();

        var subtemas = _rendimientos.Keys
            .Where(k => k.Item1 == estudianteId && subtemasMateria.Contains(k.Item2))
            .Select(k => k.Item2)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        return Task.FromResult(subtemas);
    }

    public Task<string> ObtenerNombreEstudianteAsync(int estudianteId)
    {
        return Task.FromResult(_estudiantes.GetValueOrDefault(estudianteId, $"Estudiante #{estudianteId}"));
    }

    public Task<string> ObtenerNombreMateriaAsync(int materiaId)
    {
        return Task.FromResult(_materias.GetValueOrDefault(materiaId, $"Materia #{materiaId}"));
    }
}
