

namespace TrenzaIA.Domain.Entities
{
    public class Opcion : BaseEntity
    {
        public string Texto { get; set; }
        public int EsCorrecta { get; set; } // 1 = True, 0 = False (para compatibilidad con Oracle 18c)

        public int PreguntaId { get; set; }
        public Pregunta Pregunta { get; set; }
    }
}