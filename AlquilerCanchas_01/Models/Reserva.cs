using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AlquilerCanchas.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        public DateTime FechaHoraInicio { get; set; }

        [Required]
        [Range(1, 4, ErrorMessage = "La duración debe ser entre 1 y 4 horas")]
        public int DuracionHoras { get; set; }

        public string Estado { get; set; } = "Pendiente";


        // Relación con Cancha.

        public int CanchaId { get; set; }
        public Cancha Cancha { get; set; }

        // Relación con el usuario
        public string? UsuarioId { get; set; }
        public IdentityUser? Usuario { get; set; }
    }
}