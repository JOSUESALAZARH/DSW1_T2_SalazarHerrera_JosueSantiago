using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_SalazarHerrera_JosueSantiago.Models
{
    public class Vehiculo : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese la placa")]
        [StringLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la marca")]
        [StringLength(60)]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el modelo")]
        [StringLength(60)]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el año")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "Ingrese el precio")]
        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Ingrese un precio válido mayor que cero")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Seleccione el estado")]
        [StringLength(20)]
        [RegularExpression("^(Disponible|Reservado|Mantenimiento)$",
            ErrorMessage = "Seleccione un estado válido")]
        public string Estado { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Anio < 1900 || Anio > DateTime.Now.Year + 1)
            {
                yield return new ValidationResult(
                    "Ingrese un año válido",
                    new[] { nameof(Anio) });
            }
        }
    }
}
