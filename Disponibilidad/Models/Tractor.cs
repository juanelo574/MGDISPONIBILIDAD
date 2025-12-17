using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Disponibilidad.Models
{
    public class Tractor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TractorId { get; set; }
        public int Codigo { get; set; }
        public string? Marca { get; set; }
        public string? Serie { get; set; }
        public bool Estado { get; set; }
        public string? Foto { get; set; }

        public virtual ICollection<Implemento>? Implementos { get; set; } 
    }
}
