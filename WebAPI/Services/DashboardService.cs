using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.DTOs.Dashboard;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services;

public class DashboardService : IDashboardService
{
    private readonly WebAPIDbContext _context;

    public DashboardService(WebAPIDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardResumenDto> GetResumenAsync()
    {
        var saldoInicial = await _context.Cuentas.AsNoTracking()
            .SumAsync(c => (decimal?)c.SaldoInicial) ?? 0m;

        var totalIngresos = await _context.Movimientos.AsNoTracking()
            .Where(m => m.Tipo.ToLower() == "ingreso")
            .SumAsync(m => (decimal?)m.Monto) ?? 0m;

        var totalGastos = await _context.Movimientos.AsNoTracking()
            .Where(m => m.Tipo.ToLower() == "gasto")
            .SumAsync(m => (decimal?)m.Monto) ?? 0m;

        var gastosPorCategoria = await _context.Movimientos
            .AsNoTracking()
            .Include(m => m.Categoria)
            .Where(m => m.Tipo.ToLower() == "gasto")
            .GroupBy(m => new { m.IdCategoria, Nombre = m.Categoria!.Nombre })
            .Select(g => new GastoPorCategoriaDto
            {
                IdCategoria = g.Key.IdCategoria,
                NombreCategoria = g.Key.Nombre,
                Total = g.Sum(x => x.Monto)
            })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return new DashboardResumenDto
        {
            SaldoInicialCuentas = saldoInicial,
            TotalIngresos = totalIngresos,
            TotalGastos = totalGastos,
            Balance = saldoInicial + totalIngresos - totalGastos,
            GastosPorCategoria = gastosPorCategoria
        };
    }
}
