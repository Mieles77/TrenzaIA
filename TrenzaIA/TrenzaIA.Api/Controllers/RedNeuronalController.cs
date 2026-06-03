using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using TrenzaIA.Application.RedNeuronal;

namespace TrenzaIA.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedNeuronalController : ControllerBase
    {
        private readonly IRedNeuronalService _redNeuronalService;

        public RedNeuronalController(IRedNeuronalService redNeuronalService)
        {
            _redNeuronalService = redNeuronalService;
        }

        [HttpGet]
        [Route("redneuronal/estudiante/{estudianteId}/subtema/{subtemaId}")]
        public async Task<IActionResult> GetBySubtema(int estudianteId, int subtemaId)
        {
            try
            {
                var resultado = await _redNeuronalService.EvaluarSubtemaAsync(estudianteId, subtemaId);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return Problem($"Error al evaluar subtema: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("redneuronal/estudiante/{estudianteId}/desventajas")]
        public async Task<IActionResult> DesventajasBySubtema(int estudianteId)
        {
            try
            {
                var analisis = await _redNeuronalService.AnalizarDesventajasAsync(estudianteId);
                return Ok(analisis);
            }
            catch (Exception ex)
            {
                return Problem($"Error al analizar desventajas: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("redneuronal/estudiante/{estudianteId}/materia/{materiaId}/desventajas")]
        public async Task<IActionResult> DesventajaByMateria(int estudianteId, int materiaId)
        {
            try
            {
                var analisis = await _redNeuronalService.AnalizarDesventajasPorMateriaAsync(estudianteId, materiaId);
                return Ok(analisis);
            }
            catch (Exception ex)
            {
                return Problem($"Error al analizar desventajas por materia: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("redneuronal/estudiante/{estudianteId}/resumen-materias")]
        public async Task<IActionResult> RendimientoByMateria(int estudianteId)
        {
            try
            {
                var analisis = await _redNeuronalService.AnalizarDesventajasAsync(estudianteId);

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

                return Ok(new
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
                return Problem($"Error al generar resumen: {ex.Message}");
            }
        }

        static string ClasificarNivelMateria(double promDesventaja) => promDesventaja switch
        {
            >= 0.75 => "Crítico",
            >= 0.55 => "Bajo",
            >= 0.40 => "Intermedio",
            >= 0.20 => "Bueno",
            _ => "Excelente"
        };
    }
}