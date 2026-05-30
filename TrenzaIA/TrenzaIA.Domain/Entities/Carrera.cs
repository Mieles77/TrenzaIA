using TrenzaIA.Domain.Interfaces;

namespace TrenzaIA.Domain.Entities
{
    public class Carrera : BaseEntity, IEntity
    {
        public string? Nombre { get; set; }
    }
}