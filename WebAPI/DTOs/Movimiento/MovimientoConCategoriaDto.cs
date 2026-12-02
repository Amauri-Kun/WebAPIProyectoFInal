using System.ComponentModel.DataAnnotations;
using WebAPI.Validations;
namespace WebAPI.DTOs.Movimiento;

public class MovimientoConCategoriaDto
{
    public int IdMovimiento { get; set; }
    public string FirebaseUid { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public int IdCuenta { get; set; }
    public string? Descripcion { get; set; }
    [Required(ErrorMessage = "El monto es obligatorio.")]
    [DecimalMin(0.01, ErrorMessage = "El monto debe ser mayor a 0.")]
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
}
