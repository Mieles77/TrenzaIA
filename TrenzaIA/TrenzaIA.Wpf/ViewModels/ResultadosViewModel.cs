using System.Collections.ObjectModel;
using TrenzaIA.Wpf.Commands;

namespace TrenzaIA.Wpf.ViewModels
{
    public class ResultadosViewModel : BaseViewModel
    {
        private int _puntajeGlobal;
        public int PuntajeGlobal { get => _puntajeGlobal; set => SetField(ref _puntajeGlobal, value); }

        private int _maximoPuntajeGlobal;
        public int MaximoPuntajeGlobal { get => _maximoPuntajeGlobal; set => SetField(ref _maximoPuntajeGlobal, value); }

        private int _correctas;
        public int Correctas { get => _correctas; set => SetField(ref _correctas, value); }

        private int _incorrectas;
        public int Incorrectas { get => _incorrectas; set => SetField(ref _incorrectas, value); }

        private int _sinResponder;
        public int SinResponder { get => _sinResponder; set => SetField(ref _sinResponder, value); }

        private string _mensajeDesempeno = "";
        public string MensajeDesempeno { get => _mensajeDesempeno; set => SetField(ref _mensajeDesempeno, value); }

        private string _percentilTexto = "";
        public string PercentilTexto { get => _percentilTexto; set => SetField(ref _percentilTexto, value); }

        private string _subtituloSimulacro = "";
        public string SubtituloSimulacro { get => _subtituloSimulacro; set => SetField(ref _subtituloSimulacro, value); }

        private MateriaScoreViewModel? _areaMasDebil;
        public MateriaScoreViewModel? AreaMasDebil { get => _areaMasDebil; set => SetField(ref _areaMasDebil, value); }

        public ObservableCollection<MateriaScoreViewModel> Materias { get; } = new();

        public ResultadosViewModel()
        {
        }
    }

    public class MateriaScoreViewModel : BaseViewModel
    {
        public string NombreMateria { get; set; } = "";
        
        private int _puntaje;
        public int Puntaje { get => _puntaje; set => SetField(ref _puntaje, value); }

        private double _porcentaje;
        public double Porcentaje { get => _porcentaje; set => SetField(ref _porcentaje, value); }

        private int _correctas;
        public int Correctas { get => _correctas; set => SetField(ref _correctas, value); }

        private int _totalPreguntas;
        public int TotalPreguntas { get => _totalPreguntas; set => SetField(ref _totalPreguntas, value); }

        public string ColorMateria { get; set; } = "#2D8A4E"; // Default color

        public ObservableCollection<SubtemaScoreViewModel> Subtemas { get; } = new();
    }

    public class SubtemaScoreViewModel : BaseViewModel
    {
        public string NombreSubtema { get; set; } = "";
        public int Correctas { get; set; }
        public int TotalPreguntas { get; set; }
        
        public double Porcentaje => TotalPreguntas > 0 ? (double)Correctas / TotalPreguntas * 100 : 0;
        public string TextoResultado => $"{Correctas}/{TotalPreguntas}";
    }
}
