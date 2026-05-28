using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrenzaIA.Wpf.Models;
using TrenzaIA.Wpf.Models.Entities;

namespace TrenzaIA.Wpf.ViewModels.Services
{    
    public class DashboardService
    {
        private readonly UsuarioService _usuarioService = new();
        private readonly SimulacroService _simulacroService = new();
        private readonly MateriaService _materiaService = new();
        
        private const int MaxScorePorArea = 100;
        
        private static string IconForMateria(string nombre)
        {
            if (nombre.Contains("Lectura", StringComparison.OrdinalIgnoreCase) ||
                nombre.Contains("Critica", StringComparison.OrdinalIgnoreCase) ||
                nombre.Contains("Crítica", StringComparison.OrdinalIgnoreCase))
                return "📖";
            if (nombre.Contains("Mat", StringComparison.OrdinalIgnoreCase))
                return "∑";
            if (nombre.Contains("Social", StringComparison.OrdinalIgnoreCase) ||
                nombre.Contains("Ciudadan", StringComparison.OrdinalIgnoreCase))
                return "👥";
            if (nombre.Contains("Natural", StringComparison.OrdinalIgnoreCase) ||
                nombre.Contains("Ciencia", StringComparison.OrdinalIgnoreCase))
                return "🌿";
            if (nombre.Contains("Ingl", StringComparison.OrdinalIgnoreCase))
                return "🌐";
            return "📚";
        }

        public async Task<DashboardData> CargarAsync(int usuarioId)
        {
            var data = new DashboardData();

            // ── 1. Datos del usuario ──────────────────────────────────────────
            try
            {
                var usuario = await _usuarioService.GetUsuarioByIdAsync(usuarioId);
                if (usuario != null && !string.IsNullOrWhiteSpace(usuario.Nombre))
                {                    
                    var partes = usuario.Nombre.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    data.UserName = partes[0]; // primer nombre
                    data.UserInitials = string.Concat(partes.Take(2).Select(p => char.ToUpper(p[0])));
                    data.UserRole = "Estudiante";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DashboardService] Error cargando usuario: {ex.Message}");
            }

            // ── 2. Simulacros del usuario ─────────────────────────────────────
            List<Simulacro> simulacros = new();
            try
            {
                simulacros = await _simulacroService.GetSimulacrosByUsuarioIdAsync(usuarioId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DashboardService] Error cargando simulacros: {ex.Message}");
            }

            data.SimulacrosCompleted = simulacros.Count;

            // ── 3. Historial de progreso (puntaje de cada simulacro) ──────────
            data.ProgressHistory = simulacros
                .OrderBy(s => s.CreatedAt)
                .Select((s, i) => new SimulacroScore
                {
                    Label = string.IsNullOrWhiteSpace(s.Nombre) ? $"Simulacro {i + 1}" : s.Nombre,
                    Score = (int)Math.Round(s.puntaje)
                })
                .ToList();

            // ── 4. Puntaje global (promedio de los últimos 6 simulacros) ──────
            if (simulacros.Count > 0)
            {
                var ultimos = simulacros.OrderByDescending(s => s.CreatedAt).Take(6).ToList();
                double promedio = ultimos.Average(s => s.puntaje);                
                data.GlobalScore = (int)Math.Round(promedio <= 100 ? promedio * 5 : promedio);
                data.MaxGlobalScore = 500;
            }

            // ── 5. Rendimiento por área (basado en MateriaId de cada simulacro) ─
            try
            {
                var materias = await _materiaService.ObtenerMaterias();
                if (materias.Count > 0 && simulacros.Count > 0)
                {
                    var areaPerfs = new List<AreaPerformance>();

                    foreach (var materia in materias)
                    {
                        var simsDeMateria = simulacros
                            .Where(s => s.MateriaId == materia.Id)
                            .ToList();

                        if (simsDeMateria.Count == 0) continue;

                        double promArea = simsDeMateria.Average(s => s.puntaje);                        
                        int scoreArea = (int)Math.Round(promArea > 100 ? promArea / 5.0 : promArea);

                        areaPerfs.Add(new AreaPerformance
                        {
                            AreaName = materia.Nombre,
                            Icon = IconForMateria(materia.Nombre),
                            Score = scoreArea,
                            MaxScore = MaxScorePorArea
                        });
                    }

                    if (areaPerfs.Count > 0)
                        data.AreaPerformances = areaPerfs;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DashboardService] Error cargando materias: {ex.Message}");
            }

            // ── 6. Próximo simulacro (estimado: +7 días del último) ───────────
            if (simulacros.Count > 0)
            {
                var ultimo = simulacros.Max(s => s.CreatedAt);
                var proximo = ultimo.AddDays(7);
                data.NextSimulacroDate = proximo.ToString("d 'de' MMMM 'de' yyyy",
                    new System.Globalization.CultureInfo("es-ES"));
            }

            // ── 7. Percentil estimado (simple: basado en puntaje global) ─────            
            data.Percentile = (int)Math.Round((double)data.GlobalScore / data.MaxGlobalScore * 100);

            return data;
        }
    }
}
