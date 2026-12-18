using System.ComponentModel.DataAnnotations;

namespace BibliotecaPrestamos.Models;

public enum TipoLector
{
    [Display(Name = "Estudiante")]
    Estudiante,
    [Display(Name = "Docente")]
    Docente,
    [Display(Name = "Externo")]
    Externo
}

public class Prestamo : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Código del lector")]
    [Required(ErrorMessage = "Ingresa el código del lector.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "El código del lector debe contener exactamente 6 dígitos. Ejemplo: 123456.")]
    public string CodigoLector { get; set; } = "";

    [Display(Name = "Nombre del lector")]
    [Required(ErrorMessage = "Ingresa el nombre del lector.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 60 caracteres.")]
    public string NombreLector { get; set; } = "";

    [Display(Name = "Tipo de lector")]
    [Required(ErrorMessage = "Selecciona el tipo de lector.")]
    [EnumDataType(typeof(TipoLector), ErrorMessage = "Selecciona un tipo de lector válido.")]
    public TipoLector? TipoLector { get; set; }

    [Display(Name = "Título del libro")]
    [Required(ErrorMessage = "Ingresa el título del libro.")]
    [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
    public string TituloLibro { get; set; } = "";

    [Display(Name = "Código del ejemplar")]
    [Required(ErrorMessage = "Ingresa el código del ejemplar.")]
    [RegularExpression(@"^LIB-\d{4}$", ErrorMessage = "Usa el formato LIB- seguido de 4 dígitos. Ejemplo: LIB-0042.")]
    public string CodigoEjemplar { get; set; } = "";

    [Display(Name = "Fecha de préstamo")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Selecciona la fecha del préstamo.")]
    public DateTime? FechaPrestamo { get; set; } = DateTime.Today;

    [Display(Name = "Fecha de devolución")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Selecciona la fecha de devolución.")]
    public DateTime? FechaDevolucion { get; set; }

    public int PlazoMaximoDias => TipoLector switch
    {
        global::BibliotecaPrestamos.Models.TipoLector.Estudiante => 7,
        global::BibliotecaPrestamos.Models.TipoLector.Docente => 15,
        global::BibliotecaPrestamos.Models.TipoLector.Externo => 3,
        _ => 0
    };

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaPrestamo.HasValue && FechaPrestamo.Value.Date != DateTime.Today)
        {
            yield return new ValidationResult(
                "La fecha del préstamo debe ser la fecha de hoy.",
                new[] { nameof(FechaPrestamo) });
        }

        if (FechaPrestamo.HasValue && FechaDevolucion.HasValue)
        {
            if (FechaDevolucion.Value.Date <= FechaPrestamo.Value.Date)
            {
                yield return new ValidationResult(
                    "La devolución debe ser posterior a la fecha del préstamo.",
                    new[] { nameof(FechaDevolucion) });
            }
            else if (PlazoMaximoDias > 0 &&
                     (FechaDevolucion.Value.Date - FechaPrestamo.Value.Date).TotalDays > PlazoMaximoDias)
            {
                yield return new ValidationResult(
                    $"El plazo máximo para {TipoLector?.ToString().ToLowerInvariant()} es de {PlazoMaximoDias} días.",
                    new[] { nameof(FechaDevolucion) });
            }
        }
    }
}
