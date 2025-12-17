using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Disponibilidad.Models
{
    public class Implemento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ImplementoID { get; set; }
        public int Codigo { get; set; }
        public string? Tipo { get; set; }

        public int TractorId { get; set; }

        [ForeignKey("TractorId")]
        public virtual Tractor? Tractor { get; set; }


    }
}
