using System.ComponentModel.DataAnnotations;

namespace AlquilerCanchas.Models
{
    public class Cancha
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "El precio debe ser mayor a 0 o menor a 1000000")]
        public decimal PrecioHora { get; set; }

        public bool Activa { get; set; } = true;

        // Navegación: una cancha tiene muchas reservas
        public ICollection<Reserva> Reservas { get; set; }
    }
}