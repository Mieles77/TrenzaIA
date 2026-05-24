using TrenzaIA.Wpf.Models.Interfaces;

namespace TrenzaIA.Wpf.Models.Entities
{
    public class Pregunta : BaseEntity, IEntity
    {
        public int SubtemaId { get; set; }
        public Subtema? Subtema { get; set; }
        public string Enunciado { get; set; }
        public string justificacion { get; set; }

        public string Nombre { get; set; }
    }
}