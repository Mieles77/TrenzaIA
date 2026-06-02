using System;
using System.Collections.Generic;
using System.Windows.Input;
using TrenzaIA.Wpf.Commands;

namespace TrenzaIA.Wpf.ViewModels
{
    public class PreguntaRevision
    {
        public int Numero { get; set; }
        public string Enunciado { get; set; } = "";
        public string RespuestaEstudiante { get; set; } = "";
        public string RespuestaCorrecta { get; set; } = "";
        public bool EsCorrecta { get; set; }
        public string Icono => EsCorrecta ? "✔️" : "❌";
        public string ColorIndicador => EsCorrecta ? "#10B981" : "#EF4444"; // Verde esmeralda o rojo coral
    }

    public class ResultadosViewModel : BaseViewModel
    {
        private double _porcentajeAciertos;
        public double PorcentajeAciertos
        {
            get => _porcentajeAciertos;
            set
            {
                if (SetField(ref _porcentajeAciertos, value))
                {
                    OnPropertyChanged(nameof(PorcentajeAciertosDisplay));
                }
            }
        }

        public string PorcentajeAciertosDisplay => $"{_porcentajeAciertos:0}%";

        private string _mensajeMotivacional = "";
        public string MensajeMotivacional
        {
            get => _mensajeMotivacional;
            set => SetField(ref _mensajeMotivacional, value);
        }

        private string _detalleMensaje = "";
        public string DetalleMensaje
        {
            get => _detalleMensaje;
            set => SetField(ref _detalleMensaje, value);
        }

        private int _cantidadCorrectas;
        public int CantidadCorrectas
        {
            get => _cantidadCorrectas;
            set => SetField(ref _cantidadCorrectas, value);
        }

        private int _cantidadIncorrectas;
        public int CantidadIncorrectas
        {
            get => _cantidadIncorrectas;
            set => SetField(ref _cantidadIncorrectas, value);
        }

        private string _tiempoPromedio = "";
        public string TiempoPromedio
        {
            get => _tiempoPromedio;
            set => SetField(ref _tiempoPromedio, value);
        }

        private string _puntuacion = "";
        public string Puntuacion
        {
            get => _puntuacion;
            set => SetField(ref _puntuacion, value);
        }

        private List<PreguntaRevision> _preguntasRevision = new();
        public List<PreguntaRevision> PreguntasRevision
        {
            get => _preguntasRevision;
            set => SetField(ref _preguntasRevision, value);
        }

        public ICommand CerrarCommand { get; }

        public ResultadosViewModel(Action cerrarAction)
        {
            CerrarCommand = new RelayCommand(_ => cerrarAction?.Invoke());
        }
    }
}
