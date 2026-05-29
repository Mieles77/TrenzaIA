using TrenzaIA.Domain.Interfaces;

namespace TrenzaIA.Domain.Entities
{
    public class Subtema : BaseEntity, IEntity
    {
        public string? Nombre { get; set; }

        public int MateriaId { get; set; }
        public Materia? Materia { get; set; }
    }
}