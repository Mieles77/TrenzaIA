using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using TrenzaIA.Wpf.Commands;
using TrenzaIA.Wpf.Models.Entities;
using TrenzaIA.Wpf.ViewModels.Services;

namespace TrenzaIA.Wpf.ViewModels
{
    public class SimulacroViewModel : BaseViewModel
    {
        #region Campos y Propiedades
        // ─── Servicios API ────────────────────────────────────────────────────
        private readonly PreguntaService _preguntaService;
        private readonly OpcionService _opcionService;
        private readonly MateriaService _materiaService;
        private readonly SubtemaService _subtemaService;
        private readonly RespuestaEstudianteService _respuestaService;
        private readonly SimulacroService _simulacroService;

        // ─── IDs del contexto ─────────────────────────────────────────────────
        private int _simulacroId;
        private readonly int _usuarioId;
        private readonly string _tipoSimulacro;
        private readonly bool _conTemporizador;
        private int numPreguntas;

        // ─── Timer ────────────────────────────────────────────────────────────
        private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
        private int _segundosRestantes;

        private string _tiempoDisplay = "";
        public string TiempoDisplay { get => _tiempoDisplay; set => SetField(ref _tiempoDisplay, value); }

        // ─── Preguntas cargadas desde la API ──────────────────────────────────
        private readonly List<PreguntaCargada> _preguntas = new();
        private int _indiceActual;

        // ─── Propiedades enlazadas al XAML ────────────────────────────────────
        private string _titulo = "";
        public string Titulo { get => _titulo; set => SetField(ref _titulo, value); }

        private string _subtitulo = "";
        public string Subtitulo { get => _subtitulo; set => SetField(ref _subtitulo, value); }

        private string _materia = "";
        public string Materia { get => _materia; set => SetField(ref _materia, value); }

        private string _enunciado = "";
        public string Enunciado { get => _enunciado; set => SetField(ref _enunciado, value); }

        private string _textoPregunta = "";
        public string TextoPregunta { get => _textoPregunta; set => SetField(ref _textoPregunta, value); }

        private int _preguntaActual;
        public int PreguntaActual { get => _preguntaActual; set => SetField(ref _preguntaActual, value); }

        private int _totalPreguntas;
        public int TotalPreguntas { get => _totalPreguntas; set => SetField(ref _totalPreguntas, value); }

        private double _progreso;
        public double Progreso { get => _progreso; set => SetField(ref _progreso, value); }

        private bool _puedeAnterior;
        public bool PuedeAnterior { get => _puedeAnterior; set => SetField(ref _puedeAnterior, value); }

        private bool _puedeSiguiente;
        public bool PuedeSiguiente { get => _puedeSiguiente; set => SetField(ref _puedeSiguiente, value); }

        private bool _esUltima;
        public bool EsUltima
        {
            get => _esUltima;
            set { SetField(ref _esUltima, value); OnPropertyChanged(nameof(TextoBotonSiguiente)); }
        }

        public string TextoBotonSiguiente => EsUltima ? "Finalizar ✓" : "Siguiente →";

        private bool _estaCargando = true;
        public bool EstaCargando { get => _estaCargando; set => SetField(ref _estaCargando, value); }

        private string _mensajeCarga = "Cargando simulacro...";
        public string MensajeCarga { get => _mensajeCarga; set => SetField(ref _mensajeCarga, value); }

        // Opciones de la pregunta actual
        public ObservableCollection<OpcionViewModel> Opciones { get; } = new();

        // Dots de progreso (círculos)
        public ObservableCollection<DotViewModel> Dots { get; } = new();

        // Respuestas guardadas: índice → OpcionViewModel seleccionada
        private readonly Dictionary<int, OpcionViewModel> _respuestas = new();

        // ─── Commands ─────────────────────────────────────────────────────────
        public ICommand AnteriorCommand { get; }
        public ICommand SiguienteCommand { get; }
        public ICommand SeleccionarOpcionCommand { get; }
        public ICommand SalirCommand { get; }

        #endregion
        // ─── Constructor ──────────────────────────────────────────────────────
        public SimulacroViewModel(int usuarioId, string tipoCuestionario, bool conTemporizador)
        {
            _usuarioId = usuarioId;
            _tipoSimulacro = tipoCuestionario;
            _conTemporizador = conTemporizador;

            // Inicializar servicios
            _preguntaService = new PreguntaService();
            _opcionService = new OpcionService();
            _materiaService = new MateriaService();
            _subtemaService = new SubtemaService();
            _respuestaService = new RespuestaEstudianteService();
            _simulacroService = new SimulacroService();                

            // Commands
            AnteriorCommand = new RelayCommand(_ => Anterior(), _ => _indiceActual > 0);
            SiguienteCommand = new RelayCommand(_ => Siguiente());
            SeleccionarOpcionCommand = new RelayCommand(letra => SeleccionarOpcion(letra as string ?? ""));
            SalirCommand = new RelayCommand(_ => Salir());

            // Timer
            _segundosRestantes = 5400; // 90 minutos por defecto
            _timer.Tick += (_, _) => TickTimer();

            // Iniciar carga asíncrona
            _ = CargarSimulacroAsync();
        }

        // ─── Carga asíncrona desde la API ─────────────────────────────────────
        private async Task CargarSimulacroAsync()
        {
            try
            {
                EstaCargando = true;
                MensajeCarga = "Cargando simulacro...";
            
                IEnumerable<Pregunta> preguntas;
                if (_tipoSimulacro.Contains("Matematicas")){preguntas = await _preguntaService.ObtenerPreguntasPorMateriaId(1, 25);}
                else if (_tipoSimulacro.Contains("Lectura")){preguntas = await _preguntaService.ObtenerPreguntasPorMateriaId(2, 25);}
                else if (_tipoSimulacro.Contains("naturales")){preguntas = await _preguntaService.ObtenerPreguntasPorMateriaId(3, 20);}
                else if (_tipoSimulacro.Contains("sociales")){preguntas = await _preguntaService.ObtenerPreguntasPorMateriaId(4, 20);}
                else if (_tipoSimulacro.Contains("Ingl")){preguntas = await _preguntaService.ObtenerPreguntasPorMateriaId(5, 25);}
                else{preguntas = await _preguntaService.ObtenerPreguntasRandom(90);}

                foreach (var pregunta in preguntas)
                {
                    var materia = await _subtemaService.ObtenerMateriaPorSubtemaId(pregunta.SubtemaId);
                    var opciones = await _opcionService.ObtenerOpcionesPorPreguntaId(pregunta.Id);

                    _preguntas.Add(new PreguntaCargada
                    {
                        Pregunta = pregunta,
                        NombreMateria = materia.Nombre ?? "",
                        Opciones = opciones
                    });
                }

                TotalPreguntas = _preguntas.Count;
                if (TotalPreguntas == 0)
                {
                    MensajeCarga = "No se encontraron preguntas.";
                    return;
                }

                ActualizarTiempo();

                // Inicializar dots
                InicializarDots();

                // Cargar primera pregunta
                CargarPregunta(0);

                // Iniciar timer
                _timer.Start();

                EstaCargando = false;
            }
            catch (Exception ex)
            {
                MensajeCarga = $"Error al cargar: {ex.Message}";
                Console.WriteLine($"Error cargando simulacro: {ex}");
            }
        }

        // ─── Timer ────────────────────────────────────────────────────────────
        private void TickTimer()
        {
            if (_segundosRestantes <= 0)
            {
                _timer.Stop();
                _ = MostrarResultados();
                return;
            }
            _segundosRestantes--;
            ActualizarTiempo();
        }

        private void ActualizarTiempo()
        {
            var ts = TimeSpan.FromSeconds(_segundosRestantes);
            if (_conTemporizador)
                TiempoDisplay = $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}";   
        
        }

        // ─── Navegación ───────────────────────────────────────────────────────
        private void Anterior()
        {
            if (_indiceActual > 0)
                CargarPregunta(--_indiceActual);
        }

        private void Siguiente()
        {
            if (_indiceActual < TotalPreguntas - 1)
                CargarPregunta(++_indiceActual);
            else
                _ = MostrarResultados();
        }

        // ─── Selección de opción ──────────────────────────────────────────────
        private void SeleccionarOpcion(string letra)
        {
            // Buscar la opción seleccionada
            OpcionViewModel? seleccionada = null;
            foreach (var op in Opciones)
            {
                op.Seleccionada = op.Letra == letra;
                if (op.Letra == letra)
                    seleccionada = op;
            }

            if (seleccionada != null)
                _respuestas[_indiceActual] = seleccionada;

            // Actualizar dot
            if (_indiceActual < Dots.Count)
                Dots[_indiceActual].Respondida = true;
        }

        // ─── Carga de pregunta ────────────────────────────────────────────────
        private void CargarPregunta(int indice)
        {
            var p = _preguntas[indice];
            PreguntaActual = indice + 1;
            Materia = p.NombreMateria;
            Subtitulo = $"{p.NombreMateria} · Pregunta {PreguntaActual} de {TotalPreguntas}";
            Enunciado = p.Pregunta.Enunciado ?? "";
            TextoPregunta = $"Pregunta {PreguntaActual} de {TotalPreguntas}";
            Progreso = (double)PreguntaActual / TotalPreguntas * 100;
            PuedeAnterior = indice > 0;
            EsUltima = indice == TotalPreguntas - 1;
            PuedeSiguiente = true;

            // Cargar opciones
            Opciones.Clear();
            var letras = new[] { "A", "B", "C", "D", "E", "F" };

            // Verificar si hay respuesta guardada para esta pregunta
            OpcionViewModel? respuestaGuardada = _respuestas.TryGetValue(indice, out var rg) ? rg : null;

            for (int i = 0; i < p.Opciones.Count && i < letras.Length; i++)
            {
                var opcion = p.Opciones[i];
                var ovm = new OpcionViewModel(letras[i], opcion.Texto ?? "")
                {
                    EsCorrecta = opcion.EsCorrecta,
                    OpcionId = opcion.Id,
                    Seleccionada = respuestaGuardada?.OpcionId == opcion.Id
                };
                Opciones.Add(ovm);
            }

            // Actualizar dot activo
            for (int i = 0; i < Dots.Count; i++)
                Dots[i].Activo = i == indice;
        }

        // ─── Dots ─────────────────────────────────────────────────────────────
        private void InicializarDots()
        {
            Dots.Clear();
            for (int i = 0; i < TotalPreguntas; i++)
                Dots.Add(new DotViewModel { Activo = i == 0 });
        }

        // ─── Resultados ───────────────────────────────────────────────────────
        private async Task MostrarResultados()
        {
            _timer.Stop();

            // Enviar respuestas a la API
            int correctas = 0;
            int respondidas = _respuestas.Count;
            int enviadas = 0;

            var simulacro = await _simulacroService.CreateSimulacroAsync(new Simulacro
            {
                UsuarioId = _usuarioId,
                puntaje = correctas,
            });

            _simulacroId = simulacro.Id;
            foreach (var kvp in _respuestas)
            {
                int indice = kvp.Key;
                var opcionSeleccionada = kvp.Value;

                if (opcionSeleccionada.EsCorrecta)
                    correctas++;

                // Crear la respuesta en la API
                try
                {
                    var respuesta = new RespuestaEstudiante
                    {
                        PreguntaId = _preguntas[indice].Pregunta.Id,
                        OpcionId = opcionSeleccionada.OpcionId,
                        UsuarioId = _usuarioId,
                        SimulacroId = _simulacroId,
                        tiempoSegundos = 5400 - _segundosRestantes // tiempo utilizado
                    };

                    bool ok = await _respuestaService.CrearRespuestaEstudiante(respuesta);
                    if (ok) enviadas++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al enviar respuesta {indice}: {ex.Message}");
                }
            }            

            MessageBox.Show(
                $"Simulacro finalizado.\n\n" +
                $"✅ Correctas: {correctas} de {TotalPreguntas}\n" +
                $"📝 Respondidas: {respondidas} de {TotalPreguntas}\n" +
                $"❌ Sin responder: {TotalPreguntas - respondidas}\n" +
                $"💾 Respuestas guardadas: {enviadas}",
                "Resultados", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Salir()
        {
            var r = MessageBox.Show("¿Deseas salir del simulacro?", "Salir",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r == MessageBoxResult.Yes)
            {
                _timer.Stop();
                // Cerrar solo la ventana del cuestionario, no toda la app
                foreach (Window window in Application.Current.Windows)
                {
                    if (window.DataContext == this)
                    {
                        window.Close();
                        break;
                    }
                }
            }
        }
    }

    // ─── Modelo interno para preguntas cargadas ──────────────────────────────
    internal class PreguntaCargada
    {
        public Pregunta Pregunta { get; set; } = new();
        public string NombreMateria { get; set; } = "";
        public List<Opcion> Opciones { get; set; } = new();
    }

    // ─── DotViewModel (círculos de progreso) ──────────────────────────────────
    public class DotViewModel : BaseViewModel
    {
        private bool _activo;
        public bool Activo { get => _activo; set => SetField(ref _activo, value); }

        private bool _respondida;
        public bool Respondida { get => _respondida; set => SetField(ref _respondida, value); }
    }
}