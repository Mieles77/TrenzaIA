using TrenzaIA.Domain.Interfaces;

namespace TrenzaIA.Domain.Entities
{
    public class Usuario : BaseEntity, IEntity
    {
        public string? Nombre { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? Contraseña { get; set; }

        public int CarreraId { get; set;}
        public Carrera? Carrera { get; set;}
        public Subtema? SubtemaDesventaja { get; set; }
    }
}