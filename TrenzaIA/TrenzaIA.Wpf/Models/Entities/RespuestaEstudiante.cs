using TrenzaIA.Wpf.Models.Interfaces;

namespace TrenzaIA.Wpf.Models.Entities
{
    public class RespuestaEstudiante : BaseEntity, IEntity
    {
        public int PreguntaId { get; set; }
        public Pregunta? Pregunta { get; set; }
        public int OpcionId { get; set; }
        public Opcion? Opcion { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int tiempoSegundos { get; set; }
        public int SimulacroId { get; set; }
        public Simulacro? Simulacro { get; set; }
    }
}