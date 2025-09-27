using System.ComponentModel.DataAnnotations;

namespace PruebaEvaluacion02.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public string? UsuarioId { get; set; }

        [Required]
        public DateTime FechaExpiracion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
