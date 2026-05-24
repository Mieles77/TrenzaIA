using TrenzaIA.Wpf.Models.Interfaces;

namespace TrenzaIA.Wpf.Models.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

    }
}