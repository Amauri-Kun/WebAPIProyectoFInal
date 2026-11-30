namespace WebAPI.DTOs.Presupuesto;

public class PresupuestoVsGastoDto
{
    public int IdPresupuesto { get; set; }
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public decimal Limite { get; set; }
    public decimal Gastado { get; set; }
    public decimal Diferencia { get; set; }
    public int Mes { get; set; }
    public int Anio { get; set; }
}
