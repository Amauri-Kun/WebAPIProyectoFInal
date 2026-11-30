using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.DTOs.Presupuesto;
using WebAPI.Models;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services;

public class PresupuestoService : IPresupuestoService
{
    private readonly WebAPIDbContext _context;

    public PresupuestoService(WebAPIDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PresupuestoResponseDto>> GetAllAsync()
    {
        var entities = await _context.Presupuestos
            .AsNoTracking()
            .OrderByDescending(p => p.Anio)
            .ThenByDescending(p => p.Mes)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<PresupuestoResponseDto?> GetByIdAsync(int id)
    {
        var entity = await _context.Presupuestos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPresupuesto == id);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<IEnumerable<PresupuestoVsGastoDto>> GetVsGastoAsync(int? mes = null, int? anio = null)
    {
        var mesFiltro = mes ?? DateTime.Now.Month;
        var anioFiltro = anio ?? DateTime.Now.Year;

        var presupuestos = await _context.Presupuestos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Mes == mesFiltro && p.Anio == anioFiltro)
            .ToListAsync();

        var gastosPorCategoria = await _context.Movimientos
            .AsNoTracking()
            .Where(m => m.Fecha.Month == mesFiltro
                        && m.Fecha.Year == anioFiltro
                        && m.Tipo.ToLower() == "gasto")
            .GroupBy(m => m.IdCategoria)
            .Select(g => new { IdCategoria = g.Key, Gastado = g.Sum(x => x.Monto) })
            .ToDictionaryAsync(x => x.IdCategoria, x => x.Gastado);

        return presupuestos.Select(p =>
        {
            gastosPorCategoria.TryGetValue(p.IdCategoria, out var gastado);
            return new PresupuestoVsGastoDto
            {
                IdPresupuesto = p.IdPresupuesto,
                IdCategoria = p.IdCategoria,
                NombreCategoria = p.Categoria?.Nombre ?? string.Empty,
                Limite = p.Limite,
                Gastado = gastado,
                Diferencia = p.Limite - gastado,
                Mes = p.Mes,
                Anio = p.Anio
            };
        }).ToList();
    }

    public async Task<PresupuestoResponseDto> CreateAsync(PresupuestoCreateDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await EnsureCategoriaExistsAsync(dto.IdCategoria);

            var entity = new Presupuesto
            {
                IdCategoria = dto.IdCategoria,
                Limite = dto.Limite,
                Mes = dto.Mes,
                Anio = dto.Anio
            };

            _context.Presupuestos.Add(entity);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return MapToResponse(entity);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PresupuestoResponseDto?> UpdateAsync(int id, PresupuestoUpdateDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Presupuestos.FirstOrDefaultAsync(p => p.IdPresupuesto == id);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            await EnsureCategoriaExistsAsync(dto.IdCategoria);

            entity.IdCategoria = dto.IdCategoria;
            entity.Limite = dto.Limite;
            entity.Mes = dto.Mes;
            entity.Anio = dto.Anio;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return MapToResponse(entity);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Presupuestos.FirstOrDefaultAsync(p => p.IdPresupuesto == id);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            _context.Presupuestos.Remove(entity);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task EnsureCategoriaExistsAsync(int idCategoria)
    {
        var existe = await _context.Categorias.AnyAsync(c => c.IdCategoria == idCategoria);
        if (!existe)
        {
            throw new InvalidOperationException($"La categoría con Id {idCategoria} no existe.");
        }
    }

    private static PresupuestoResponseDto MapToResponse(Presupuesto entity) => new()
    {
        IdPresupuesto = entity.IdPresupuesto,
        IdCategoria = entity.IdCategoria,
        Limite = entity.Limite,
        Mes = entity.Mes,
        Anio = entity.Anio
    };
}
