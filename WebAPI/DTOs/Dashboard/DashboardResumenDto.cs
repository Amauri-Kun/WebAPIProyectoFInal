namespace WebAPI.DTOs.Dashboard;

public class DashboardResumenDto
{
    public decimal Balance { get; set; }
    public decimal TotalIngresos { get; set; }
    public decimal TotalGastos { get; set; }
    public decimal SaldoInicialCuentas { get; set; }
    public List<GastoPorCategoriaDto> GastosPorCategoria { get; set; } = new();
}

public class GastoPorCategoriaDto
{
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
