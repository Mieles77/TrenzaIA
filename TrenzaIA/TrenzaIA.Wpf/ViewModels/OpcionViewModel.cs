namespace TrenzaIA.Wpf.ViewModels
{
    public class OpcionViewModel : BaseViewModel
    {
        public string Letra { get; }
        public string Texto { get; }

        private bool _seleccionada;
        public bool Seleccionada
        {
            get => _seleccionada;
            set => SetField(ref _seleccionada, value);
        }

        private bool _esCorrecta;
        public bool EsCorrecta
        {
            get => _esCorrecta;
            set => SetField(ref _esCorrecta, value);
        }

        private bool _mostrarResultado;
        public bool MostrarResultado
        {
            get => _mostrarResultado;
            set => SetField(ref _mostrarResultado, value);
        }

        public OpcionViewModel(string letra, string texto)
        {
            Letra = letra;
            Texto = texto;
        }
    }
}
