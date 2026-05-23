using TrenzaIA.Wpf.Models;

namespace TrenzaIA.Wpf.Data
{
    /// <summary>
    /// ──────────────────────────────────────────────────────────────────
    ///  AQUÍ PUEDES EDITAR O CARGAR TUS PREGUNTAS
    ///  También puedes reemplazar este método por una lectura desde JSON:
    ///    var json = File.ReadAllText("preguntas.json");
    ///    return JsonSerializer.Deserialize<Models.Simulacro>(json)!;
    /// ──────────────────────────────────────────────────────────────────
    /// </summary>
    public static class SimulacroData
    {
        public static Models.Simulacro Cargar()
        {
            return new Models.Simulacro
            {
                Titulo = "Simulacro #9",
                TiempoSegundos = 5400, // 90 minutos
                Preguntas = new List<Pregunta>
                {
                    new()
                    {
                        Numero = 1,
                        Materia = "Lectura crítica",
                        Enunciado = "Según el texto, ¿cuál es el propósito principal del autor al comparar la sociedad moderna con una máquina?",
                        RespuestaCorrecta = "B",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "Mostrar que las máquinas son superiores a los humanos." },
                            new() { Letra = "B", Texto = "Criticar la deshumanización producida por la industrialización." },
                            new() { Letra = "C", Texto = "Elogiar el avance tecnológico del siglo XX." },
                            new() { Letra = "D", Texto = "Describir el funcionamiento de una fábrica típica." },
                        }
                    },
                    new()
                    {
                        Numero = 2,
                        Materia = "Lectura crítica",
                        Enunciado = "En el texto, el autor utiliza la metáfora \"el río del tiempo\" principalmente para referirse a:",
                        RespuestaCorrecta = "B",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "La velocidad del agua." },
                            new() { Letra = "B", Texto = "El paso inevitable de los años." },
                            new() { Letra = "C", Texto = "Las inundaciones históricas." },
                            new() { Letra = "D", Texto = "Los ciclos de las estaciones." },
                        }
                    },
                    new()
                    {
                        Numero = 3,
                        Materia = "Matemáticas",
                        Enunciado = "Si f(x) = 3x² - 2x + 1, ¿cuál es el valor de f(2)?",
                        RespuestaCorrecta = "C",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "9" },
                            new() { Letra = "B", Texto = "11" },
                            new() { Letra = "C", Texto = "9" },
                            new() { Letra = "D", Texto = "13" },
                        }
                    },
                    new()
                    {
                        Numero = 4,
                        Materia = "Matemáticas",
                        Enunciado = "¿Cuál es la solución del sistema de ecuaciones: 2x + y = 7 y x - y = 2?",
                        RespuestaCorrecta = "A",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "x = 3, y = 1" },
                            new() { Letra = "B", Texto = "x = 2, y = 3" },
                            new() { Letra = "C", Texto = "x = 4, y = -1" },
                            new() { Letra = "D", Texto = "x = 1, y = 5" },
                        }
                    },
                    new()
                    {
                        Numero = 5,
                        Materia = "C. sociales",
                        Enunciado = "¿Cuál fue la principal causa económica que desencadenó la Revolución Francesa de 1789?",
                        RespuestaCorrecta = "B",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "El auge del comercio marítimo." },
                            new() { Letra = "B", Texto = "La crisis fiscal del Estado y el hambre popular." },
                            new() { Letra = "C", Texto = "La invasión napoleónica." },
                            new() { Letra = "D", Texto = "El absolutismo ilustrado." },
                        }
                    },
                    new()
                    {
                        Numero = 6,
                        Materia = "C. sociales",
                        Enunciado = "¿Cuál de los siguientes países no formó parte de los Aliados durante la Segunda Guerra Mundial?",
                        RespuestaCorrecta = "C",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "Estados Unidos" },
                            new() { Letra = "B", Texto = "Reino Unido" },
                            new() { Letra = "C", Texto = "Italia (hasta 1943)" },
                            new() { Letra = "D", Texto = "Unión Soviética" },
                        }
                    },
                    new()
                    {
                        Numero = 7,
                        Materia = "Ciencias naturales",
                        Enunciado = "¿Qué tipo de enlace mantiene unidas las dos cadenas de la doble hélice del ADN?",
                        RespuestaCorrecta = "B",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "Enlace covalente" },
                            new() { Letra = "B", Texto = "Puentes de hidrógeno" },
                            new() { Letra = "C", Texto = "Enlace iónico" },
                            new() { Letra = "D", Texto = "Fuerzas de Van der Waals" },
                        }
                    },
                    new()
                    {
                        Numero = 8,
                        Materia = "Ciencias naturales",
                        Enunciado = "Un objeto cae libremente desde el reposo. ¿Cuánto tiempo tarda en recorrer 80 m? (g = 10 m/s²)",
                        RespuestaCorrecta = "C",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "2 s" },
                            new() { Letra = "B", Texto = "3 s" },
                            new() { Letra = "C", Texto = "4 s" },
                            new() { Letra = "D", Texto = "8 s" },
                        }
                    },
                    new()
                    {
                        Numero = 9,
                        Materia = "Inglés",
                        Enunciado = "Choose the correct sentence in passive voice: 'The teacher corrected the exams.'",
                        RespuestaCorrecta = "A",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "The exams were corrected by the teacher." },
                            new() { Letra = "B", Texto = "The exams are corrected by the teacher." },
                            new() { Letra = "C", Texto = "The teacher was corrected the exams." },
                            new() { Letra = "D", Texto = "The exams have corrected by the teacher." },
                        }
                    },
                    new()
                    {
                        Numero = 10,
                        Materia = "Inglés",
                        Enunciado = "Which word best completes the sentence: 'She has been working here ___ five years.'",
                        RespuestaCorrecta = "B",
                        Opciones = new()
                        {
                            new() { Letra = "A", Texto = "since" },
                            new() { Letra = "B", Texto = "for" },
                            new() { Letra = "C", Texto = "during" },
                            new() { Letra = "D", Texto = "while" },
                        }
                    },
                }
            };
        }
    }
}
