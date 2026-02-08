using System.ComponentModel.DataAnnotations;

namespace ANI.Data.Entities
{
    public class Proyecto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public string Origen { get; set; } = string.Empty; 
        public string NaturalezaFinanciera { get; set; } = string.Empty;
        public string TipoInfraestructura { get; set; } = string.Empty;
        public string FaseInversion { get; set; } = string.Empty; // Construcción o Explotación
        public bool Activo { get; set; } = true;
    }
}