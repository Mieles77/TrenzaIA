

namespace TrenzaIA.Domain.Entities
{
    public class Opcion : BaseEntity
    {
        public string Texto { get; set; }
        public bool EsCorrecta { get; set; }

        public int PreguntaId { get; set; }
        public Pregunta Pregunta { get; set; }
    }
}