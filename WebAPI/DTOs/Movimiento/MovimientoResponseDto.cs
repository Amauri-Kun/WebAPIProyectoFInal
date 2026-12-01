namespace WebAPI.DTOs.Movimiento;

public class MovimientoResponseDto
{
    public int IdMovimiento { get; set; }
    public string FirebaseUid { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public int IdCuenta { get; set; }
    public string? Descripcion { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
}
