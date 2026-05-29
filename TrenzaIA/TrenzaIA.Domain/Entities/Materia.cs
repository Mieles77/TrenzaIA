using TrenzaIA.Domain.Interfaces;

namespace TrenzaIA.Domain.Entities
{
    public class Materia : BaseEntity, IEntity
    {
        public string? Nombre { get; set; }
    }
}