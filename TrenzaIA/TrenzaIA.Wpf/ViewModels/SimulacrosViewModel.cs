using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TrenzaIA.Wpf.Commands;
using TrenzaIA.Wpf.Models.Entities;
using TrenzaIA.Wpf.ViewModels.Services;

namespace TrenzaIA.Wpf.ViewModels
{
    public class SimulacrosViewModel : BaseViewModel
    {
        private readonly SimulacroService _simulacroService;
        private readonly RespuestaEstudianteService _respuestaService;
        private readonly PreguntaService _preguntaService;
        private readonly OpcionService _opcionService;
        private readonly SubtemaService _subtemaService;
        private readonly MateriaService _materiaService;

        private readonly int _usuarioId = TokenStorage.UsuarioId;

        public ObservableCollection<SimulacroItemViewModel> SimulacrosCompletados { get; } = new();

        public ICommand VerResultadosCommand { get; }

        public SimulacrosViewModel()
        {
            _simulacroService = new SimulacroService();
            _respuestaService = new RespuestaEstudianteService();
            _preguntaService = new PreguntaService();
            _opcionService = new OpcionService();
            _subtemaService = new SubtemaService();
            _materiaService = new MateriaService();

            VerResultadosCommand = new RelayCommand(async obj => {
                if (obj is SimulacroItemViewModel simulacroItem)
                {
                    await AbrirResultados(simulacroItem.Simulacro);
                }
            });

            _ = CargarSimulacros();
        }

        private async Task CargarSimulacros()
        {
            var simulacros = await _simulacroService.GetSimulacrosByUsuarioIdAsync(_usuarioId);
            
            SimulacrosCompletados.Clear();
            foreach (var s in simulacros.OrderByDescending(x => x.CreatedAt))
            {
                SimulacrosCompletados.Add(new SimulacroItemViewModel
                {
                    Simulacro = s,
                    Titulo = string.IsNullOrWhiteSpace(s.Nombre) ? "Simulacro" : s.Nombre,
                    Detalles = $"{s.CreatedAt:dd MMM} · {s.puntaje} pts",
                    Puntaje = (int)s.puntaje
                });
            }
        }

        private async Task AbrirResultados(Simulacro simulacro)
        {
            var respuestas = await _respuestaService.ObtenerRespuestasPorSimulacroId(simulacro.Id);
            var todasPreguntas = await _preguntaService.ObtenerPreguntas();
            var todosSubtemas = await _subtemaService.ObtenerSubtemas();
            var todasMaterias = await _materiaService.ObtenerMaterias();
            
            var resultadosVM = new ResultadosViewModel
            {
                SubtituloSimulacro = $"{simulacro.CreatedAt:dd 'de' MMMM 'de' yyyy} · Revisión · {simulacro.Nombre}",
                PercentilTexto = "Revisión de resultados previos",
                PuntajeGlobal = (int)simulacro.puntaje
            };

            var statsMateria = new System.Collections.Generic.Dictionary<int, (string Nombre, int Correctas, int Total)>();
            var statsSubtema = new System.Collections.Generic.Dictionary<int, (string Nombre, int MateriaId, int Correctas, int Total)>();
            int correctasTotales = 0;

            foreach (var r in respuestas)
            {
                var pregunta = todasPreguntas.FirstOrDefault(p => p.Id == r.PreguntaId);
                if (pregunta == null) continue;

                var subtema = todosSubtemas.FirstOrDefault(s => s.Id == pregunta.SubtemaId);
                var materia = todasMaterias.FirstOrDefault(m => m.Id == subtema?.MateriaId);

                if (subtema == null || materia == null) continue;

                if (!statsMateria.ContainsKey(materia.Id))
                    statsMateria[materia.Id] = (materia.Nombre, 0, 0);
                var ms = statsMateria[materia.Id];
                statsMateria[materia.Id] = (ms.Nombre, ms.Correctas, ms.Total + 1);

                if (!statsSubtema.ContainsKey(subtema.Id))
                    statsSubtema[subtema.Id] = (subtema.Nombre, subtema.MateriaId, 0, 0);
                var ss = statsSubtema[subtema.Id];
                statsSubtema[subtema.Id] = (ss.Nombre, ss.MateriaId, ss.Correctas, ss.Total + 1);

                var opciones = await _opcionService.ObtenerOpcionesPorPreguntaId(pregunta.Id);
                var opcionSeleccionada = opciones.FirstOrDefault(o => o.Id == r.OpcionId);
                bool esCorrecta = opcionSeleccionada?.EsCorrecta ?? false;

                if (esCorrecta)
                {
                    correctasTotales++;
                    var msC = statsMateria[materia.Id];
                    statsMateria[materia.Id] = (msC.Nombre, msC.Correctas + 1, msC.Total);

                    var ssC = statsSubtema[subtema.Id];
                    statsSubtema[subtema.Id] = (ssC.Nombre, ssC.MateriaId, ssC.Correctas + 1, ssC.Total);
                }
            }

            resultadosVM.Correctas = correctasTotales;
            resultadosVM.Incorrectas = respuestas.Count - correctasTotales;
            resultadosVM.SinResponder = 0; // Asumimos todas respondidas si están en DB o no guardamos vacías
            resultadosVM.MaximoPuntajeGlobal = statsMateria.Count * 100;

            MateriaScoreViewModel areaMasDebil = null;
            var colores = new[] { "#2D8A4E", "#C8962A", "#8B5E3C", "#2563EB", "#DC2626", "#7C3AED", "#DB2777" };
            int colorIdx = 0;

            foreach (var kvp in statsMateria)
            {
                double porcentaje = kvp.Value.Total > 0 ? (double)kvp.Value.Correctas / kvp.Value.Total * 100 : 0;
                int puntajeMateria = (int)Math.Round(porcentaje);

                var materiaVM = new MateriaScoreViewModel
                {
                    NombreMateria = kvp.Value.Nombre,
                    Correctas = kvp.Value.Correctas,
                    TotalPreguntas = kvp.Value.Total,
                    Porcentaje = porcentaje,
                    Puntaje = puntajeMateria,
                    ColorMateria = colores[colorIdx % colores.Length]
                };
                colorIdx++;

                foreach (var subKvp in statsSubtema.Where(s => s.Value.MateriaId == kvp.Key))
                {
                    materiaVM.Subtemas.Add(new SubtemaScoreViewModel
                    {
                        NombreSubtema = subKvp.Value.Nombre,
                        Correctas = subKvp.Value.Correctas,
                        TotalPreguntas = subKvp.Value.Total
                    });
                }

                resultadosVM.Materias.Add(materiaVM);

                if (areaMasDebil == null || materiaVM.Porcentaje < areaMasDebil.Porcentaje)
                {
                    areaMasDebil = materiaVM;
                }
            }

            resultadosVM.AreaMasDebil = areaMasDebil;

            if (resultadosVM.MaximoPuntajeGlobal > 0)
            {
                double porcentajeGlobal = (double)resultadosVM.PuntajeGlobal / resultadosVM.MaximoPuntajeGlobal;
                if (porcentajeGlobal >= 0.8) resultadosVM.MensajeDesempeno = "¡Excelente desempeño!";
                else if (porcentajeGlobal >= 0.6) resultadosVM.MensajeDesempeno = "¡Muy buen avance!";
                else if (porcentajeGlobal >= 0.4) resultadosVM.MensajeDesempeno = "¡Sigue practicando!";
                else resultadosVM.MensajeDesempeno = "¡Hay margen de mejora!";
            }

            var barraLateral = Application.Current.Windows.OfType<TrenzaIA.Wpf.Views.BarraLateral>().FirstOrDefault();
            if (barraLateral != null)
            {
                var resultadosPage = new TrenzaIA.Wpf.ResultadosPage(resultadosVM);
                barraLateral.MainFrame.Navigate(resultadosPage);
            }
        }
    }

    public class SimulacroItemViewModel : BaseViewModel
    {
        public Simulacro Simulacro { get; set; }
        public string Titulo { get; set; }
        public string Detalles { get; set; }
        public int Puntaje { get; set; }
    }
}
