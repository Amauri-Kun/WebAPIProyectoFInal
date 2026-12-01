using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.DTOs.Cuenta;
using WebAPI.Models;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services;

public class CuentaService : ICuentaService
{
    private readonly WebAPIDbContext _context;

    public CuentaService(WebAPIDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CuentaResponseDto>> GetAllAsync(string firebaseUid)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entities = await _context.Cuentas
            .AsNoTracking()
            .Where(c => c.FirebaseUid == firebaseUid)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<CuentaResponseDto?> GetByIdAsync(string firebaseUid, int id)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entity = await _context.Cuentas.AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCuenta == id && c.FirebaseUid == firebaseUid);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<CuentaResponseDto> CreateAsync(CuentaCreateDto dto)
    {
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = new Cuenta
            {
                FirebaseUid = firebaseUid,
                Nombre = dto.Nombre.Trim(),
                TipoCuenta = dto.TipoCuenta.Trim(),
                SaldoInicial = dto.SaldoInicial
            };

            _context.Cuentas.Add(entity);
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

    public async Task<CuentaResponseDto?> UpdateAsync(int id, CuentaUpdateDto dto)
    {
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Cuentas
                .FirstOrDefaultAsync(c => c.IdCuenta == id && c.FirebaseUid == firebaseUid);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            entity.Nombre = dto.Nombre.Trim();
            entity.TipoCuenta = dto.TipoCuenta.Trim();
            entity.SaldoInicial = dto.SaldoInicial;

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
            var entity = await _context.Cuentas
                .FirstOrDefaultAsync(c => c.IdCuenta == id && c.FirebaseUid == firebaseUid);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            var hasMovimientos = await _context.Movimientos.AnyAsync(m => m.IdCuenta == id);
            if (hasMovimientos)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la cuenta porque tiene movimientos asociados.");
            }

            _context.Cuentas.Remove(entity);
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

    private static CuentaResponseDto MapToResponse(Cuenta entity) => new()
    {
        IdCuenta = entity.IdCuenta,
        FirebaseUid = entity.FirebaseUid,
        Nombre = entity.Nombre,
        TipoCuenta = entity.TipoCuenta,
        SaldoInicial = entity.SaldoInicial
    };
}
