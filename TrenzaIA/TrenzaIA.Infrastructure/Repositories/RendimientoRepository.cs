using Microsoft.EntityFrameworkCore;
using TrenzaIA.Application.RedNeuronal;
using TrenzaIA.Application.RedNeuronal.Modelos;
using TrenzaIA.Infrastructure.Repositories;
using TrenzaIA.Infrastructure.Persistencia;

namespace TrenzaIA.Infrastructure.Repositories;

public class RendimientoRepository : IRendimientoRepository
{
    private readonly TrenzaIADbContext _context;

    public RendimientoRepository(TrenzaIADbContext context)
    {
        _context = context;
    }

    public async Task<EntradaRendimientoSubtema> ObtenerRendimientoSubtemaAsync(int estudianteId, int subtemaId)
    {        
        var metricas = await _context.RespuestasEstudiantes
            .Where(r => r.UsuarioId == estudianteId && r.Pregunta.SubtemaId == subtemaId)
            .GroupBy(r => new { r.UsuarioId, r.Pregunta.SubtemaId })
            .Select(g => new
            {
                Total = g.Count(),
                Correctas = g.Count(r => r.Opcion.EsCorrecta == true),
                Incorrectas = g.Count(r => r.Opcion.EsCorrecta == false),
                TiempoTotal = g.Sum(r => r.tiempoSegundos),
                Simulacros = g.Select(r => r.SimulacroId).Distinct().Count()
            })
            .FirstOrDefaultAsync();

        if (metricas == null || metricas.Total == 0)
        {
            return new EntradaRendimientoSubtema
            {
                TotalPreguntas = 0,
                RespuestasCorrectas = 0,
                RespuestasIncorrectas = 0,
                PorcentajeAcierto = 0.0,
                TiempoPromedioRespuesta = 0,
                SimulacrosPresentados = 0
            };
        }

        return new EntradaRendimientoSubtema
        {
            TotalPreguntas = metricas.Total,
            RespuestasCorrectas = metricas.Correctas,
            RespuestasIncorrectas = metricas.Incorrectas,
            PorcentajeAcierto = Math.Round((double)metricas.Correctas / metricas.Total, 2),
            TiempoPromedioRespuesta = (int)Math.Round((double)metricas.TiempoTotal / metricas.Total),
            SimulacrosPresentados = metricas.Simulacros
        };
    }

    public async Task<InfoSubtema> ObtenerInfoSubtemaAsync(int subtemaId)
    {
        var subtema = await _context.Subtemas
            .Include(s => s.Materia)
            .Where(s => s.Id == subtemaId)
            .FirstOrDefaultAsync();

        if (subtema == null)
        {
            return new InfoSubtema(subtemaId, "Subtema Desconocido", "Materia Desconocida", 0);
        }

        return new InfoSubtema(subtemaId, subtema.Nombre, subtema.Materia.Nombre, subtema.MateriaId);
    }

    public async Task<List<int>> ObtenerTodosLosSubtemasDelEstudianteAsync(int estudianteId)
    {
        return await _context.RespuestasEstudiantes
            .Where(r => r.UsuarioId == estudianteId)
            .Select(r => r.Pregunta.SubtemaId)
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();
    }

    public async Task<List<int>> ObtenerSubtemasPorMateriaAsync(int estudianteId, int materiaId)
    {
        // Filtra las respuestas del estudiante que pertenezcan a una materia específica
        return await _context.RespuestasEstudiantes
            .Where(r => r.UsuarioId == estudianteId && r.Pregunta.Subtema.MateriaId == materiaId)
            .Select(r => r.Pregunta.SubtemaId)
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();
    }

    public async Task<string> ObtenerNombreEstudianteAsync(int estudianteId)
    {
        var estudiante = await _context.Usuarios
            .Where(u => u.Id == estudianteId)
            .Select(u => u.Nombre)
            .FirstOrDefaultAsync();

        return estudiante ?? $"Estudiante #{estudianteId}";
    }

    public async Task<string> ObtenerNombreMateriaAsync(int materiaId)
    {
        var materia = await _context.Materias
            .Where(m => m.Id == materiaId)
            .Select(m => m.Nombre)
            .FirstOrDefaultAsync();

        return materia ?? $"Materia #{materiaId}";
    }
}