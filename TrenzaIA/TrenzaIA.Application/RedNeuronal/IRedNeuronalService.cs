using TrenzaIA.Application.RedNeuronal.Modelos;

namespace TrenzaIA.Application.RedNeuronal;

/// Interfaz del servicio de Red Neuronal para análisis de desventajas del estudiante.
public interface IRedNeuronalService
{
    /// Analiza el desempeño del estudiante en un subtema específico.
    Task<ResultadoDesventajaSubtema> EvaluarSubtemaAsync(int estudianteId, int subtemaId);

    /// Analiza TODOS los subtemas de un estudiante e identifica sus desventajas.
    /// Retorna un reporte completo ordenado por mayor desventaja.
    Task<AnalisisDesventajasEstudiante> AnalizarDesventajasAsync(int estudianteId);

    /// Analiza las desventajas del estudiante filtradas por una materia específica.
    Task<AnalisisDesventajasEstudiante> AnalizarDesventajasPorMateriaAsync(int estudianteId, int materiaId);
}
