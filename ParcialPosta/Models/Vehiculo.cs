using System.ComponentModel.DataAnnotations;

namespace ParcialPosta.Models
{
    public class Vehiculo
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string Patente { get; set; }

        public int IdTipoVehiculo { get; set; }

        [Range(1950, 2026, ErrorMessage = "El año del vehículo no puede ser menor a 1950 y mayor al año actual")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required]
        [Display(Name = "Nombre del dueño")]
        public string NombreDuenio { get; set; }

        // Relacion
        public TipoVehiculo? TipoVehiculo { get; set; }    

    }
}
