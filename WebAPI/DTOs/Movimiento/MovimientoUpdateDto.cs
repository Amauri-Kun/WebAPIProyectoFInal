using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs.Movimiento;

public class MovimientoUpdateDto
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [MaxLength(128)]
    public string FirebaseUid { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "IdCategoria inválido.")]
    public int IdCategoria { get; set; }

    [Required(ErrorMessage = "La cuenta es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "IdCuenta inválido.")]
    public int IdCuenta { get; set; }

    [StringLength(250, ErrorMessage = "La descripción no puede superar 250 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "El monto debe ser mayor a 0.")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El tipo no puede superar 50 caracteres.")]
    public string Tipo { get; set; } = string.Empty;
}
