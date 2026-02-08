using System.ComponentModel.DataAnnotations;

namespace ANI.Data.Entities
{
    public class Incidencia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProyectoId { get; set; } // Para saber a qué proyecto pertenece

        [Required]
        public string IndicadorCodigo { get; set; } = string.Empty; // Código de desempeño

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaReporte { get; set; } = DateTime.Now;

        public string UbicacionGPS { get; set; } = string.Empty; // Coordenadas

        public string FotoUrl { get; set; } = string.Empty; // Ruta de la imagen

        public string Estado { get; set; } = "Abierto"; // Abierto, En Proceso, Cerrado

        // Relación con la tabla Proyecto
        public Proyecto? Proyecto { get; set; }
    }
}