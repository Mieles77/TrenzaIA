using TrenzaIA.Wpf.Models.Interfaces;

namespace TrenzaIA.Wpf.Models.Entities
{
    public class Simulacro : BaseEntity, IEntity
    {
        public string Nombre { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public int MateriaId { get; set; }
        public Materia? Materia { get; set; }
        public float puntaje { get; set; }
    }
}