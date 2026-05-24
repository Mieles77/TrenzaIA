using TrenzaIA.Wpf.Models.Interfaces;

namespace TrenzaIA.Wpf.Models.Entities
{
    public class Opcion : BaseEntity, IEntity
    {
        public string Texto { get; set; }
        public bool EsCorrecta { get; set; }

        public int PreguntaId { get; set; }
        public Pregunta? Pregunta { get; set; }
    }
}