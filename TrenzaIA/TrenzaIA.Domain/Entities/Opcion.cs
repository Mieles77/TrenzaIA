using TrenzaIA.Domain.Interfaces;

namespace TrenzaIA.Domain.Entities
{
    public class Opcion : BaseEntity, IEntity
    {
        public string? Texto { get; set; }
        public bool EsCorrecta { get; set; }

        public int PreguntaId { get; set; }
        public Pregunta? Pregunta { get; set; }
    }
}