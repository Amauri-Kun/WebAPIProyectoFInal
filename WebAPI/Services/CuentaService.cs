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

    public async Task<IEnumerable<CuentaResponseDto>> GetAllAsync()
    {
        var entities = await _context.Cuentas
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<CuentaResponseDto?> GetByIdAsync(int id)
    {
        var entity = await _context.Cuentas.AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCuenta == id);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<CuentaResponseDto> CreateAsync(CuentaCreateDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = new Cuenta
            {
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
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Cuentas.FirstOrDefaultAsync(c => c.IdCuenta == id);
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

    public async Task<bool> DeleteAsync(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Cuentas.FirstOrDefaultAsync(c => c.IdCuenta == id);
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

    private static CuentaResponseDto MapToResponse(Cuenta entity) => new()
    {
        IdCuenta = entity.IdCuenta,
        Nombre = entity.Nombre,
        TipoCuenta = entity.TipoCuenta,
        SaldoInicial = entity.SaldoInicial
    };
}
