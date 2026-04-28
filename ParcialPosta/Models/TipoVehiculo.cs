using System.ComponentModel.DataAnnotations;

namespace ParcialPosta.Models
{
    public class TipoVehiculo
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Tipo de vehículo")]
        public string Descripcion { get; set; } 

        // Relacion
        public ICollection<Vehiculo> Vehiculos { get; set; }
    }
}
