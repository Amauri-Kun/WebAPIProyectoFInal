namespace WebAPI.DTOs.Cuenta;

public class CuentaResponseDto
{
    public int IdCuenta { get; set; }
    public string FirebaseUid { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string TipoCuenta { get; set; } = string.Empty;
    public decimal SaldoInicial { get; set; }
}
