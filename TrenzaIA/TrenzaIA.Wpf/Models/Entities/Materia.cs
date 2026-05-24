using TrenzaIA.Wpf.Models.Interfaces;

namespace TrenzaIA.Wpf.Models.Entities
{
    public class Materia : BaseEntity, IEntity
    {
        public string Nombre { get; set; }
    }
}