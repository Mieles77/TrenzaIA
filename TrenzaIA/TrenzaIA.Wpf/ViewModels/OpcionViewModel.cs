namespace TrenzaIA.Wpf.ViewModels
{
    public class OpcionViewModel : BaseViewModel
    {
        private string _letra = "";
        public string Letra { get => _letra; set => SetField(ref _letra, value); }

        private string _texto = "";
        public string Texto { get => _texto; set => SetField(ref _texto, value); }

        private bool _seleccionada;
        public bool Seleccionada { get => _seleccionada; set => SetField(ref _seleccionada, value); }

        private bool _esCorrecta;
        public bool EsCorrecta { get => _esCorrecta; set => SetField(ref _esCorrecta, value); }

        /// <summary>ID de la opción en la API (para guardar respuestas)</summary>
        public int OpcionId { get; set; }

        private bool _mostrarResultado;
        public bool MostrarResultado
        {
            get => _mostrarResultado;
            set => SetField(ref _mostrarResultado, value);
        }

        public OpcionViewModel(string letra, string texto)
        {
            _letra = letra;
            _texto = texto;
        }

        public OpcionViewModel() { }
    }
}
