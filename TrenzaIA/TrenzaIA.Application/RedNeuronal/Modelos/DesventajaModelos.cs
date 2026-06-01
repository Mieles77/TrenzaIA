namespace TrenzaIA.Application.RedNeuronal.Modelos;

/// Datos de entrada para analizar el rendimiento del estudiante en un subtema.
/// Se normalizan antes de pasar a la red neuronal.
public class EntradaRendimientoSubtema
{
    public int TotalPreguntas { get; set; }

    public int RespuestasCorrectas { get; set; }

    public int RespuestasIncorrectas { get; set; }

    public double PorcentajeAcierto { get; set; }

    public double TiempoPromedioRespuesta { get; set; }

    public int SimulacrosPresentados { get; set; }


    /// Convierte los datos a un array normalizado para la red neuronal.
    public double[] ToArrayNormalizado()
    {
        return new double[]
        {
            // Normalizar total de preguntas (asumimos máx 100)
            Math.Min(TotalPreguntas / 100.0, 1.0),
            // Porcentaje de acierto ya está entre 0 y 1
            PorcentajeAcierto,
            // Ratio de incorrectas vs total
            TotalPreguntas > 0 ? (double)RespuestasIncorrectas / TotalPreguntas : 0.5,
            // Tiempo promedio normalizado (asumimos máx 300 segundos)
            Math.Min(TiempoPromedioRespuesta / 300.0, 1.0),
            // Simulacros presentados normalizado (asumimos máx 20)
            Math.Min(SimulacrosPresentados / 20.0, 1.0),
            // Consistencia: si respondió pocas preguntas, penalizar
            TotalPreguntas >= 5 ? 1.0 : TotalPreguntas / 5.0
        };
    }
}

/// Resultado del análisis de desventaja del estudiante en un subtema.
public class ResultadoDesventajaSubtema
{
    public int SubtemaId { get; set; }

    public string NombreSubtema { get; set; } = string.Empty;

    public string NombreMateria { get; set; } = string.Empty;

    /// Puntaje de desventaja predicho por la red neuronal (0.0 = sin desventaja, 1.0 = máxima desventaja).
    public double PuntajeDesventaja { get; set; }

    /// Nivel de dominio interpretado: "Crítico", "Bajo", "Intermedio", "Alto", "Dominado".
    public string NivelDominio { get; set; } = string.Empty;

    public int TotalPreguntas { get; set; }

    public int RespuestasCorrectas { get; set; }

    public int RespuestasIncorrectas { get; set; }

    public double PorcentajeAcierto { get; set; }

    public string Recomendacion { get; set; } = string.Empty;

    public bool EsDesventaja { get; set; }
}

/// DTO que resume las desventajas de un estudiante.
public class AnalisisDesventajasEstudiante
{
    public int EstudianteId { get; set; }

    public string NombreEstudiante { get; set; } = string.Empty;

    public DateTime FechaAnalisis { get; set; } = DateTime.UtcNow;

    public List<ResultadoDesventajaSubtema> SubtemasAnalizados { get; set; } = new();

    public List<ResultadoDesventajaSubtema> Desventajas => SubtemasAnalizados.Where(s => s.EsDesventaja).ToList();

    public ResultadoDesventajaSubtema? MayorDesventaja => SubtemasAnalizados.FirstOrDefault();

    public string Resumen { get; set; } = string.Empty;
}
