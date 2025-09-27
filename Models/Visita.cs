using System.ComponentModel.DataAnnotations;

namespace PruebaEvaluacion02.Models
{
    public class Visita : IValidatableObject
    {
        public int Id { get; set; }

        public int InmuebleId { get; set; }
        public string? UsuarioId { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public EstadoVisita Estado { get; set; }

        public string? Notas { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (FechaInicio >= FechaFin)
                yield return new ValidationResult("FechaInicio debe ser menor a FechaFin");
        }
    }
}
