using TrenzaIA.Domain.Interfaces;
using TrenzaIA.Domain.Enums;

namespace TrenzaIA.Domain.Entities
{
    public class Pregunta : BaseEntity, IEntity
    {
        public int SubtemaId { get; set; }
        public Subtema? Subtema { get; set; }
        public string? Enunciado { get; set; }
        public string? justificacion { get; set; }

        public EDificultadPregunta dificultadPregunta {get; set;}
        public string? Nombre { get; set; }
    }
}