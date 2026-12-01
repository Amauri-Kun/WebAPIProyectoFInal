using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs.Cuenta;

public class CuentaUpdateDto
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [MaxLength(128)]
    public string FirebaseUid { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de cuenta es obligatorio.")]
    [StringLength(50, ErrorMessage = "El tipo de cuenta no puede superar 50 caracteres.")]
    public string TipoCuenta { get; set; } = string.Empty;

    [Required(ErrorMessage = "El saldo inicial es obligatorio.")]
    [Range(typeof(decimal), "-999999999.99", "999999999.99", ErrorMessage = "El saldo inicial está fuera de rango.")]
    public decimal SaldoInicial { get; set; }
}
