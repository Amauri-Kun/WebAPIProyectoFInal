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

    public async Task<IEnumerable<PresupuestoResponseDto>> GetAllAsync(string firebaseUid)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entities = await _context.Presupuestos
            .AsNoTracking()
            .Where(p => p.FirebaseUid == firebaseUid)
            .OrderByDescending(p => p.Anio)
            .ThenByDescending(p => p.Mes)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<PresupuestoResponseDto?> GetByIdAsync(string firebaseUid, int id)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entity = await _context.Presupuestos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPresupuesto == id && p.FirebaseUid == firebaseUid);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<IEnumerable<PresupuestoVsGastoDto>> GetVsGastoAsync(
        string firebaseUid, int? mes = null, int? anio = null)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var mesFiltro = mes ?? DateTime.Now.Month;
        var anioFiltro = anio ?? DateTime.Now.Year;

        var presupuestos = await _context.Presupuestos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.FirebaseUid == firebaseUid
                        && p.Mes == mesFiltro
                        && p.Anio == anioFiltro)
            .ToListAsync();

        var gastosPorCategoria = await _context.Movimientos
            .AsNoTracking()
            .Where(m => m.FirebaseUid == firebaseUid
                        && m.Fecha.Month == mesFiltro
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
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await EnsureCategoriaBelongsToUserAsync(firebaseUid, dto.IdCategoria);

            var entity = new Presupuesto
            {
                FirebaseUid = firebaseUid,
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
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Presupuestos
                .FirstOrDefaultAsync(p => p.IdPresupuesto == id && p.FirebaseUid == firebaseUid);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            await EnsureCategoriaBelongsToUserAsync(firebaseUid, dto.IdCategoria);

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

    public async Task<bool> DeleteAsync(string firebaseUid, int id)
    {
        firebaseUid = firebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Presupuestos
                .FirstOrDefaultAsync(p => p.IdPresupuesto == id && p.FirebaseUid == firebaseUid);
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

    private async Task EnsureCategoriaBelongsToUserAsync(string firebaseUid, int idCategoria)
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
    }

    private static PresupuestoResponseDto MapToResponse(Presupuesto entity) => new()
    {
        IdPresupuesto = entity.IdPresupuesto,
        FirebaseUid = entity.FirebaseUid,
        IdCategoria = entity.IdCategoria,
        Limite = entity.Limite,
        Mes = entity.Mes,
        Anio = entity.Anio
    };
}
