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

    public async Task<IEnumerable<MovimientoResponseDto>> GetAllAsync(string firebaseUid, string? nombre = null)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var query = _context.Movimientos
            .AsNoTracking()
            .Where(m => m.FirebaseUid == firebaseUid);

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var term = nombre.Trim();
            query = query.Where(m =>
                m.Descripcion != null &&
                EF.Functions.Like(m.Descripcion, $"%{term}%"));
        }

        var entities = await query
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<MovimientoResponseDto?> GetByIdAsync(string firebaseUid, int id)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entity = await _context.Movimientos.AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdMovimiento == id && m.FirebaseUid == firebaseUid);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<IEnumerable<MovimientoConCategoriaDto>> GetConCategoriaAsync(
        string firebaseUid, string? nombre = null)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var query = _context.Movimientos
            .AsNoTracking()
            .Include(m => m.Categoria)
            .Where(m => m.FirebaseUid == firebaseUid);

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var term = nombre.Trim();
            query = query.Where(m =>
                m.Descripcion != null &&
                EF.Functions.Like(m.Descripcion, $"%{term}%"));
        }

        return await query
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MovimientoConCategoriaDto
            {
                IdMovimiento = m.IdMovimiento,
                FirebaseUid = m.FirebaseUid,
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

    public async Task<IEnumerable<MovimientoConCategoriaDto>> GetByMonthAsync(
        string firebaseUid, int mes, int anio, string? tipo)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var fechaInicio = new DateTime(anio, mes, 1);
        var fechaFin = fechaInicio.AddMonths(1);

        var query = _context.Movimientos
            .AsNoTracking()
            .Include(m => m.Categoria)
            .Where(m => m.FirebaseUid == firebaseUid
                        && m.Fecha >= fechaInicio
                        && m.Fecha < fechaFin);

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            query = query.Where(m => m.Tipo == tipo);
        }

        return await query
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MovimientoConCategoriaDto
            {
                IdMovimiento = m.IdMovimiento,
                FirebaseUid = m.FirebaseUid,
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
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await EnsureForeignKeysBelongToUserAsync(firebaseUid, dto.IdCategoria, dto.IdCuenta);

            var entity = new Movimiento
            {
                FirebaseUid = firebaseUid,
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
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Movimientos
                .FirstOrDefaultAsync(m => m.IdMovimiento == id && m.FirebaseUid == firebaseUid);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            await EnsureForeignKeysBelongToUserAsync(firebaseUid, dto.IdCategoria, dto.IdCuenta);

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

    public async Task<bool> DeleteAsync(string firebaseUid, int id)
    {
        firebaseUid = firebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Movimientos
                .FirstOrDefaultAsync(m => m.IdMovimiento == id && m.FirebaseUid == firebaseUid);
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

    private async Task EnsureUsuarioExistsAsync(string firebaseUid)
    {
        if (string.IsNullOrWhiteSpace(firebaseUid))
        {
            throw new KeyNotFoundException("El usuario es obligatorio.");
        }

        var existe = await _context.Usuarios.AnyAsync(u => u.FirebaseUid == firebaseUid);
        if (!existe)
        {
            throw new KeyNotFoundException($"El usuario con FirebaseUid '{firebaseUid}' no existe.");
        }
    }

    private async Task EnsureForeignKeysBelongToUserAsync(string firebaseUid, int idCategoria, int idCuenta)
    {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCategoria == idCategoria);
        if (categoria is null)
        {
            throw new InvalidOperationException($"La categoría con Id {idCategoria} no existe.");
        }

        if (categoria.FirebaseUid != firebaseUid)
        {
            throw new InvalidOperationException(
                $"La categoría con Id {idCategoria} no pertenece al usuario.");
        }

        var cuenta = await _context.Cuentas
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCuenta == idCuenta);
        if (cuenta is null)
        {
            throw new InvalidOperationException($"La cuenta con Id {idCuenta} no existe.");
        }

        if (cuenta.FirebaseUid != firebaseUid)
        {
            throw new InvalidOperationException(
                $"La cuenta con Id {idCuenta} no pertenece al usuario.");
        }
    }

    private static MovimientoResponseDto MapToResponse(Movimiento entity) => new()
    {
        IdMovimiento = entity.IdMovimiento,
        FirebaseUid = entity.FirebaseUid,
        IdCategoria = entity.IdCategoria,
        IdCuenta = entity.IdCuenta,
        Descripcion = entity.Descripcion,
        Monto = entity.Monto,
        Fecha = entity.Fecha,
        Tipo = entity.Tipo
    };
}
