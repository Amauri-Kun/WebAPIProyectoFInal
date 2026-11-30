using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.DTOs.Movimiento;
using WebAPI.Models;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services;

public class MovimientoService : IMovimientoService
{
    private readonly WebAPIDbContext _context;

    public MovimientoService(WebAPIDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MovimientoResponseDto>> GetAllAsync()
    {
        var entities = await _context.Movimientos
            .AsNoTracking()
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<MovimientoResponseDto?> GetByIdAsync(int id)
    {
        var entity = await _context.Movimientos.AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdMovimiento == id);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<IEnumerable<MovimientoConCategoriaDto>> GetConCategoriaAsync()
    {
        return await _context.Movimientos
            .AsNoTracking()
            .Include(m => m.Categoria)
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MovimientoConCategoriaDto
            {
                IdMovimiento = m.IdMovimiento,
                IdCategoria = m.IdCategoria,
                NombreCategoria = m.Categoria != null ? m.Categoria.Nombre : string.Empty,
                IdCuenta = m.IdCuenta,
                Descripcion = m.Descripcion,
                Monto = m.Monto,
                Fecha = m.Fecha,
                Tipo = m.Tipo
            })
            .ToListAsync();
    }

    public async Task<MovimientoResponseDto> CreateAsync(MovimientoCreateDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await EnsureForeignKeysExistAsync(dto.IdCategoria, dto.IdCuenta);

            var entity = new Movimiento
            {
                IdCategoria = dto.IdCategoria,
                IdCuenta = dto.IdCuenta,
                Descripcion = dto.Descripcion?.Trim(),
                Monto = dto.Monto,
                Fecha = dto.Fecha,
                Tipo = dto.Tipo.Trim()
            };

            _context.Movimientos.Add(entity);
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

    public async Task<MovimientoResponseDto?> UpdateAsync(int id, MovimientoUpdateDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Movimientos.FirstOrDefaultAsync(m => m.IdMovimiento == id);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            await EnsureForeignKeysExistAsync(dto.IdCategoria, dto.IdCuenta);

            entity.IdCategoria = dto.IdCategoria;
            entity.IdCuenta = dto.IdCuenta;
            entity.Descripcion = dto.Descripcion?.Trim();
            entity.Monto = dto.Monto;
            entity.Fecha = dto.Fecha;
            entity.Tipo = dto.Tipo.Trim();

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
            var entity = await _context.Movimientos.FirstOrDefaultAsync(m => m.IdMovimiento == id);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            _context.Movimientos.Remove(entity);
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

    public async Task<IEnumerable<MovimientoConCategoriaDto>> GetByMonthAsync(int mes, int anio, string? tipo)
    {
        var fechaInicio = new DateTime(anio, mes, 1);
        var fechaFin = fechaInicio.AddMonths(1);

        var query = _context.Movimientos
            .AsNoTracking()
            .Include(m => m.Categoria)
            .Where(m => m.Fecha >= fechaInicio && m.Fecha < fechaFin);

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            query = query.Where(m => m.Tipo == tipo);
        }

        return await query
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MovimientoConCategoriaDto
            {
                IdMovimiento = m.IdMovimiento,
                IdCategoria = m.IdCategoria,
                NombreCategoria = m.Categoria != null ? m.Categoria.Nombre : string.Empty,
                IdCuenta = m.IdCuenta,
                Descripcion = m.Descripcion,
                Monto = m.Monto,
                Fecha = m.Fecha,
                Tipo = m.Tipo
            })
            .ToListAsync();
    }

    private async Task EnsureForeignKeysExistAsync(int idCategoria, int idCuenta)
    {
        var categoriaExiste = await _context.Categorias.AnyAsync(c => c.IdCategoria == idCategoria);
        if (!categoriaExiste)
        {
            throw new InvalidOperationException($"La categoría con Id {idCategoria} no existe.");
        }

        var cuentaExiste = await _context.Cuentas.AnyAsync(c => c.IdCuenta == idCuenta);
        if (!cuentaExiste)
        {
            throw new InvalidOperationException($"La cuenta con Id {idCuenta} no existe.");
        }
    }

    private static MovimientoResponseDto MapToResponse(Movimiento entity) => new()
    {
        IdMovimiento = entity.IdMovimiento,
        IdCategoria = entity.IdCategoria,
        IdCuenta = entity.IdCuenta,
        Descripcion = entity.Descripcion,
        Monto = entity.Monto,
        Fecha = entity.Fecha,
        Tipo = entity.Tipo
    };
}
