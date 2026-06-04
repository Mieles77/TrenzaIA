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
        var respuestas = await _context.RespuestasEstudiantes
            .Where(r => r.UsuarioId == estudianteId && r.Pregunta.SubtemaId == subtemaId)
            .Select(r => new { 
                r.Opcion.EsCorrecta, 
                r.tiempoSegundos, 
                r.SimulacroId 
            })
            .ToListAsync();

        if (respuestas == null || respuestas.Count == 0)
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

        int total = respuestas.Count;
        int correctas = respuestas.Count(r => r.EsCorrecta);
        int incorrectas = total - correctas;
        int tiempoTotal = respuestas.Sum(r => r.tiempoSegundos);
        int simulacros = respuestas.Select(r => r.SimulacroId).Distinct().Count();

        return new EntradaRendimientoSubtema
        {
            TotalPreguntas = total,
            RespuestasCorrectas = correctas,
            RespuestasIncorrectas = incorrectas,
            PorcentajeAcierto = Math.Round((double)correctas / total, 2),
            TiempoPromedioRespuesta = (int)Math.Round((double)tiempoTotal / total),
            SimulacrosPresentados = simulacros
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