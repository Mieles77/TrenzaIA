namespace TrenzaIA.Wpf.Models
{
    public class Opcion
    {
        public string Letra { get; set; } = "";   // "A", "B", "C", "D"
        public string Texto { get; set; } = "";
    }

    public class Pregunta
    {
        public int Numero { get; set; }
        public string Materia { get; set; } = "";
        public string Enunciado { get; set; } = "";
        public List<Opcion> Opciones { get; set; } = new();
        public string RespuestaCorrecta { get; set; } = ""; // "A", "B", "C" o "D"
    }

    public class Simulacro
    {
        public string Titulo { get; set; } = "";
        public int TiempoSegundos { get; set; } = 5400; // 90 min default
        public List<Pregunta> Preguntas { get; set; } = new();
    }
}
