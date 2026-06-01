using TrenzaIA.Application.RedNeuronal.Modelos;

namespace TrenzaIA.Application.RedNeuronal;

/// Servicio que utiliza una Red Neuronal MLP para analizar el rendimiento de los estudiantes
/// e identificar en qué subtemas tienen desventajas.
/// 
/// La red neuronal recibe como entrada las métricas de rendimiento de un estudiante en un subtema 
/// (porcentaje de acierto, total de preguntas, tiempo, etc.) y predice un "puntaje de desventaja"
/// que va de 0 (sin desventaja) a 1 (desventaja máxima/crítica).
public class RedNeuronalService : IRedNeuronalService
{
    private readonly RedNeuronalMLP _redNeuronal;
    private readonly IRendimientoRepository _rendimientoRepo;

    // Umbral para considerar un subtema como "desventaja"
    private const double UMBRAL_DESVENTAJA = 0.6;

    public RedNeuronalService(IRendimientoRepository rendimientoRepo)
    {
        _rendimientoRepo = rendimientoRepo;

        // Arquitectura de la red: 6 entradas, 2 capas ocultas (12 y 8 neuronas), 1 salida
        // Entradas: [totalPreguntas_norm, porcentajeAcierto, ratioIncorrectas, tiempoPromedio_norm, simulacros_norm, consistencia]
        // Salida: [puntajeDesventaja] (0 = sin desventaja, 1 = máxima desventaja)
        _redNeuronal = new RedNeuronalMLP(
            arquitectura: new[] { 6, 12, 8, 1 },
            tasaAprendizaje: 0.15,
            semilla: 42
        );

        // Entrenar con datos base de referencia para calibrar la red
        EntrenarRedConDatosBase();
    }

    /// Entrena la red neuronal con datos de referencia que representan patrones conocidos
    /// de rendimiento y su nivel de desventaja esperado.
    private void EntrenarRedConDatosBase()
    {
        var datosEntrenamiento = new List<(double[] Entradas, double[] SalidaEsperada)>
        {
            // [totalPreguntas_norm, %acierto, ratioIncorrectas, tiempoPromedio_norm, simulacros_norm, consistencia]
            // => [puntajeDesventaja]

            // ── Estudiante con desempeño EXCELENTE (desventaja baja) ──
            (new[] { 0.50, 0.95, 0.05, 0.20, 0.50, 1.0 }, new[] { 0.05 }),  // 95% acierto, mucha práctica
            (new[] { 0.80, 0.90, 0.10, 0.15, 0.75, 1.0 }, new[] { 0.08 }),  // 90% acierto
            (new[] { 0.30, 0.92, 0.08, 0.25, 0.30, 1.0 }, new[] { 0.10 }),  // 92% acierto
            (new[] { 1.00, 0.88, 0.12, 0.10, 1.00, 1.0 }, new[] { 0.12 }),  // Mucha práctica, 88%

            // ── Estudiante con desempeño BUENO (desventaja leve) ──
            (new[] { 0.40, 0.80, 0.20, 0.30, 0.40, 1.0 }, new[] { 0.20 }),  // 80% acierto
            (new[] { 0.25, 0.78, 0.22, 0.35, 0.25, 1.0 }, new[] { 0.25 }),  // 78% acierto
            (new[] { 0.60, 0.75, 0.25, 0.25, 0.60, 1.0 }, new[] { 0.28 }),  // 75% acierto
            (new[] { 0.35, 0.82, 0.18, 0.40, 0.35, 1.0 }, new[] { 0.22 }),  // 82% pero lento

            // ── Estudiante con desempeño INTERMEDIO (desventaja moderada) ──
            (new[] { 0.30, 0.65, 0.35, 0.45, 0.30, 1.0 }, new[] { 0.40 }),  // 65% acierto
            (new[] { 0.20, 0.60, 0.40, 0.50, 0.20, 1.0 }, new[] { 0.45 }),  // 60% acierto
            (new[] { 0.15, 0.68, 0.32, 0.55, 0.15, 1.0 }, new[] { 0.42 }),  // 68% pero poca práctica
            (new[] { 0.50, 0.55, 0.45, 0.35, 0.50, 1.0 }, new[] { 0.50 }),  // 55% con práctica

            // ── Estudiante con desempeño BAJO (desventaja alta) ──
            (new[] { 0.20, 0.40, 0.60, 0.60, 0.15, 1.0 }, new[] { 0.70 }),  // 40% acierto
            (new[] { 0.10, 0.35, 0.65, 0.70, 0.10, 1.0 }, new[] { 0.75 }),  // 35% acierto, poca práctica
            (new[] { 0.30, 0.30, 0.70, 0.50, 0.30, 1.0 }, new[] { 0.78 }),  // 30% acierto
            (new[] { 0.15, 0.45, 0.55, 0.65, 0.10, 0.6 }, new[] { 0.68 }),  // 45% con poca consistencia

            // ── Estudiante con desempeño CRÍTICO (desventaja máxima) ──
            (new[] { 0.10, 0.20, 0.80, 0.80, 0.05, 0.4 }, new[] { 0.90 }),  // 20% acierto
            (new[] { 0.05, 0.15, 0.85, 0.90, 0.05, 0.2 }, new[] { 0.95 }),  // 15% acierto, casi sin práctica
            (new[] { 0.08, 0.10, 0.90, 0.85, 0.05, 0.4 }, new[] { 0.92 }),  // 10% acierto
            (new[] { 0.02, 0.05, 0.95, 0.95, 0.05, 0.2 }, new[] { 0.98 }),  // 5% acierto, mínima práctica

            // ── Estudiante SIN datos (desventaja indeterminada → alta por precaución) ──
            (new[] { 0.00, 0.50, 0.50, 0.50, 0.00, 0.0 }, new[] { 0.75 }),  // Sin datos → desventaja alta
            (new[] { 0.01, 0.00, 1.00, 0.50, 0.05, 0.2 }, new[] { 0.88 }),  // Casi sin datos, todo mal
            (new[] { 0.02, 1.00, 0.00, 0.10, 0.05, 0.4 }, new[] { 0.55 }),  // Muy pocas pero todas bien

            // ── Casos especiales: mucha práctica pero mal rendimiento ──
            (new[] { 0.80, 0.25, 0.75, 0.40, 0.80, 1.0 }, new[] { 0.85 }),  // Mucha práctica pero 25% → desventaja
            (new[] { 0.60, 0.35, 0.65, 0.50, 0.60, 1.0 }, new[] { 0.72 }),  // Práctica moderada, 35%
        };

        _redNeuronal.Entrenar(datosEntrenamiento, epocas: 2000);
    }

    public async Task<ResultadoDesventajaSubtema> EvaluarSubtemaAsync(int estudianteId, int subtemaId)
    {
        var rendimiento = await _rendimientoRepo.ObtenerRendimientoSubtemaAsync(estudianteId, subtemaId);
        var infoSubtema = await _rendimientoRepo.ObtenerInfoSubtemaAsync(subtemaId);

        var entradaNormalizada = rendimiento.ToArrayNormalizado();
        var prediccion = _redNeuronal.Predecir(entradaNormalizada);
        double puntajeDesventaja = Math.Clamp(prediccion[0], 0.0, 1.0);

        return new ResultadoDesventajaSubtema
        {
            SubtemaId = subtemaId,
            NombreSubtema = infoSubtema.NombreSubtema,
            NombreMateria = infoSubtema.NombreMateria,
            PuntajeDesventaja = Math.Round(puntajeDesventaja, 4),
            NivelDominio = ClasificarNivel(puntajeDesventaja),
            TotalPreguntas = rendimiento.TotalPreguntas,
            RespuestasCorrectas = rendimiento.RespuestasCorrectas,
            RespuestasIncorrectas = rendimiento.RespuestasIncorrectas,
            PorcentajeAcierto = Math.Round(rendimiento.PorcentajeAcierto * 100, 2),
            Recomendacion = GenerarRecomendacion(puntajeDesventaja, rendimiento),
            EsDesventaja = puntajeDesventaja >= UMBRAL_DESVENTAJA
        };
    }

    public async Task<AnalisisDesventajasEstudiante> AnalizarDesventajasAsync(int estudianteId)
    {
        var subtemas = await _rendimientoRepo.ObtenerTodosLosSubtemasDelEstudianteAsync(estudianteId);
        var nombreEstudiante = await _rendimientoRepo.ObtenerNombreEstudianteAsync(estudianteId);

        var resultados = new List<ResultadoDesventajaSubtema>();

        foreach (var subtemaId in subtemas)
        {
            var resultado = await EvaluarSubtemaAsync(estudianteId, subtemaId);
            resultados.Add(resultado);
        }

        // Ordenar por mayor desventaja primero
        resultados = resultados.OrderByDescending(r => r.PuntajeDesventaja).ToList();

        var analisis = new AnalisisDesventajasEstudiante
        {
            EstudianteId = estudianteId,
            NombreEstudiante = nombreEstudiante,
            SubtemasAnalizados = resultados,
            FechaAnalisis = DateTime.UtcNow,
            Resumen = GenerarResumen(nombreEstudiante, resultados)
        };

        return analisis;
    }

    public async Task<AnalisisDesventajasEstudiante> AnalizarDesventajasPorMateriaAsync(int estudianteId, int materiaId)
    {
        var subtemas = await _rendimientoRepo.ObtenerSubtemasPorMateriaAsync(estudianteId, materiaId);
        var nombreEstudiante = await _rendimientoRepo.ObtenerNombreEstudianteAsync(estudianteId);
        var nombreMateria = await _rendimientoRepo.ObtenerNombreMateriaAsync(materiaId);

        var resultados = new List<ResultadoDesventajaSubtema>();

        foreach (var subtemaId in subtemas)
        {
            var resultado = await EvaluarSubtemaAsync(estudianteId, subtemaId);
            resultados.Add(resultado);
        }

        resultados = resultados.OrderByDescending(r => r.PuntajeDesventaja).ToList();

        return new AnalisisDesventajasEstudiante
        {
            EstudianteId = estudianteId,
            NombreEstudiante = nombreEstudiante,
            SubtemasAnalizados = resultados,
            FechaAnalisis = DateTime.UtcNow,
            Resumen = GenerarResumen(nombreEstudiante, resultados, nombreMateria)
        };
    }

    // ─── Métodos Auxiliares ──────────────────────────────────────────────────────

    private static string ClasificarNivel(double puntajeDesventaja) => puntajeDesventaja switch
    {
        >= 0.85 => "Crítico",
        >= 0.65 => "Bajo",
        >= 0.45 => "Intermedio",
        >= 0.25 => "Alto",
        _ => "Dominado"
    };

    private static string GenerarRecomendacion(double puntajeDesventaja, EntradaRendimientoSubtema rendimiento)
    {
        if (rendimiento.TotalPreguntas < 3)
            return "No hay suficientes datos para generar una recomendación precisa. Se sugiere presentar más ejercicios de este subtema.";

        return puntajeDesventaja switch
        {
            >= 0.85 => "⚠️ Desventaja CRÍTICA. El estudiante necesita refuerzo inmediato en este subtema. " +
                        "Se recomienda revisión de los conceptos fundamentales con un tutor o material adicional.",
            >= 0.65 => "📉 Desventaja significativa. El estudiante muestra dificultades marcadas. " +
                        "Se sugiere dedicar sesiones de estudio enfocadas y practicar con ejercicios de menor dificultad.",
            >= 0.45 => "📊 Nivel intermedio. El estudiante tiene un conocimiento parcial del tema. " +
                        "Se recomienda practicar más ejercicios y revisar los errores cometidos.",
            >= 0.25 => "📈 Buen nivel. El estudiante domina la mayoría de conceptos. " +
                        "Para avanzar, se sugiere practicar con ejercicios de mayor complejidad.",
            _ => "✅ Subtema dominado. El estudiante muestra excelente comprensión. " +
                 "Puede continuar con temas más avanzados."
        };
    }

    private static string GenerarResumen(string nombre, List<ResultadoDesventajaSubtema> resultados, string? materia = null)
    {
        var desventajas = resultados.Where(r => r.EsDesventaja).ToList();

        if (desventajas.Count == 0)
        {
            return materia != null
                ? $"{nombre} no presenta desventajas significativas en {materia}. ¡Excelente desempeño!"
                : $"{nombre} no presenta desventajas significativas en ningún subtema analizado. ¡Excelente desempeño!";
        }

        var peor = desventajas.First();
        string contexto = materia != null ? $"en {materia}" : "en general";

        return $"{nombre} presenta {desventajas.Count} subtema(s) con desventaja {contexto}. " +
               $"La mayor desventaja se encuentra en \"{peor.NombreSubtema}\" " +
               $"con un puntaje de desventaja de {peor.PuntajeDesventaja:P0} " +
               $"(nivel: {peor.NivelDominio}). " +
               $"Se recomienda priorizar el refuerzo en estos subtemas.";
    }
}
