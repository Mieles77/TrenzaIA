using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using TrenzaIA.Wpf.Commands;
using TrenzaIA.Wpf.Models;

namespace TrenzaIA.Wpf.ViewModels
{
    public class SimulacroViewModel : BaseViewModel
    {
        // ─── Timer ────────────────────────────────────────────────────────────
        private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
        private int _segundosRestantes;

        private string _tiempoDisplay = "";
        public string TiempoDisplay { get => _tiempoDisplay; set => SetField(ref _tiempoDisplay, value); }

        // ─── Simulacro data ───────────────────────────────────────────────────
        private readonly Models.Simulacro _simulacro;
        private int _indiceActual;

        // ─── Propiedades de la pregunta actual ───────────────────────────────
        private string _titulo = "";
        public string Titulo { get => _titulo; set => SetField(ref _titulo, value); }

        private string _materia = "";
        public string Materia { get => _materia; set => SetField(ref _materia, value); }

        private string _subtitulo = "";
        public string Subtitulo { get => _subtitulo; set => SetField(ref _subtitulo, value); }

        private string _enunciado = "";
        public string Enunciado { get => _enunciado; set => SetField(ref _enunciado, value); }

        private int _preguntaActual;
        public int PreguntaActual { get => _preguntaActual; set => SetField(ref _preguntaActual, value); }

        private int _totalPreguntas;
        public int TotalPreguntas { get => _totalPreguntas; set => SetField(ref _totalPreguntas, value); }

        private double _progreso;
        public double Progreso { get => _progreso; set => SetField(ref _progreso, value); }

        private string _textoPregunta = "";
        public string TextoPregunta { get => _textoPregunta; set => SetField(ref _textoPregunta, value); }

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

        // Opciones de la pregunta actual
        public ObservableCollection<OpcionViewModel> Opciones { get; } = new();

        // Dots de progreso (para los círculos)
        public ObservableCollection<DotViewModel> Dots { get; } = new();

        // Respuestas guardadas por índice
        private readonly Dictionary<int, string> _respuestas = new();

        // ─── Commands ─────────────────────────────────────────────────────────
        public ICommand AnteriorCommand { get; }
        public ICommand SiguienteCommand { get; }
        public ICommand SeleccionarOpcionCommand { get; }
        public ICommand SalirCommand { get; }

        // ─── Constructor ──────────────────────────────────────────────────────
        public SimulacroViewModel(Models.Simulacro simulacro)
        {
            _simulacro = simulacro;
            _segundosRestantes = simulacro.TiempoSegundos;
            TotalPreguntas = simulacro.Preguntas.Count;
            Titulo = simulacro.Titulo;

            AnteriorCommand = new RelayCommand(_ => Anterior(), _ => _indiceActual > 0);
            SiguienteCommand = new RelayCommand(_ => Siguiente());
            SeleccionarOpcionCommand = new RelayCommand(letra => SeleccionarOpcion(letra as string ?? ""));
            SalirCommand = new RelayCommand(_ => Salir());

            _timer.Tick += (_, _) => TickTimer();
            _timer.Start();

            InicializarDots();
            CargarPregunta(_indiceActual);
        }

        // ─── Timer ────────────────────────────────────────────────────────────
        private void TickTimer()
        {
            if (_segundosRestantes <= 0)
            {
                _timer.Stop();
                MostrarResultados();
                return;
            }
            _segundosRestantes--;
            ActualizarTiempo();
        }

        private void ActualizarTiempo()
        {
            var ts = TimeSpan.FromSeconds(_segundosRestantes);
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
                MostrarResultados();
        }

        // ─── Selección de opción ──────────────────────────────────────────────
        private void SeleccionarOpcion(string letra)
        {
            _respuestas[_indiceActual] = letra;
            foreach (var op in Opciones)
                op.Seleccionada = op.Letra == letra;

            // Actualizar dot
            if (_indiceActual < Dots.Count)
                Dots[_indiceActual].Respondida = true;
        }

        // ─── Carga de pregunta ────────────────────────────────────────────────
        private void CargarPregunta(int indice)
        {
            var p = _simulacro.Preguntas[indice];
            PreguntaActual = indice + 1;
            Materia = p.Materia;
            Subtitulo = $"{p.Materia} · Pregunta {PreguntaActual} de {TotalPreguntas}";
            Enunciado = p.Enunciado;
            TextoPregunta = $"Pregunta {PreguntaActual} de {TotalPreguntas}";
            Progreso = (double)PreguntaActual / TotalPreguntas * 100;
            PuedeAnterior = indice > 0;
            EsUltima = indice == TotalPreguntas - 1;
            PuedeSiguiente = true;

            Opciones.Clear();
            string? respGuardada = _respuestas.TryGetValue(indice, out var r) ? r : null;

            foreach (var op in p.Opciones)
            {
                var ovm = new OpcionViewModel(op.Letra, op.Texto)
                {
                    Seleccionada = op.Letra == respGuardada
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
            for (int i = 0; i < TotalPreguntas; i++)
                Dots.Add(new DotViewModel { Activo = i == 0 });
        }

        // ─── Resultados ───────────────────────────────────────────────────────
        private void MostrarResultados()
        {
            _timer.Stop();
            int correctas = 0;
            for (int i = 0; i < _simulacro.Preguntas.Count; i++)
            {
                if (_respuestas.TryGetValue(i, out var resp) &&
                    resp == _simulacro.Preguntas[i].RespuestaCorrecta)
                    correctas++;
            }
            int respondidas = _respuestas.Count;
            MessageBox.Show(
                $"Simulacro finalizado.\n\n" +
                $"✅ Correctas: {correctas} de {TotalPreguntas}\n" +
                $"📝 Respondidas: {respondidas} de {TotalPreguntas}\n" +
                $"❌ Sin responder: {TotalPreguntas - respondidas}",
                "Resultados", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private static void Salir()
        {
            var r = MessageBox.Show("¿Deseas salir del simulacro?", "Salir",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        }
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