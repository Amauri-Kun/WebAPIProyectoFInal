namespace WebAPI.DTOs.Presupuesto;

public class PresupuestoResponseDto
{
    public int IdPresupuesto { get; set; }
    public int IdCategoria { get; set; }
    public decimal Limite { get; set; }
    public int Mes { get; set; }
    public int Anio { get; set; }
}
