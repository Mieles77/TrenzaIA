using TrenzaIA.Application.RedNeuronal.Modelos;

namespace TrenzaIA.Application.RedNeuronal;

public record InfoSubtema(int SubtemaId, string NombreSubtema, string NombreMateria, int MateriaId);

public interface IRendimientoRepository
{
    Task<EntradaRendimientoSubtema> ObtenerRendimientoSubtemaAsync(int estudianteId, int subtemaId);

    Task<InfoSubtema> ObtenerInfoSubtemaAsync(int subtemaId);

    Task<List<int>> ObtenerTodosLosSubtemasDelEstudianteAsync(int estudianteId);

    Task<List<int>> ObtenerSubtemasPorMateriaAsync(int estudianteId, int materiaId);

    Task<string> ObtenerNombreEstudianteAsync(int estudianteId);

    Task<string> ObtenerNombreMateriaAsync(int materiaId);
}
