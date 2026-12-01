using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.DTOs.Categoria;
using WebAPI.Models;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services;

public class CategoriaService : ICategoriaService
{
    private readonly WebAPIDbContext _context;

    public CategoriaService(WebAPIDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoriaResponseDto>> GetAllAsync(string firebaseUid)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entities = await _context.Categorias
            .AsNoTracking()
            .Where(c => c.FirebaseUid == firebaseUid)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return entities.Select(MapToResponse);
    }

    public async Task<CategoriaResponseDto?> GetByIdAsync(string firebaseUid, int id)
    {
        await EnsureUsuarioExistsAsync(firebaseUid);

        var entity = await _context.Categorias.AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCategoria == id && c.FirebaseUid == firebaseUid);
        return entity is null ? null : MapToResponse(entity);
    }

    public async Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto)
    {
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = new Categoria
            {
                FirebaseUid = firebaseUid,
                Nombre = dto.Nombre.Trim(),
                Tipo = dto.Tipo.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                Activa = dto.Activa
            };

            _context.Categorias.Add(entity);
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

    public async Task<CategoriaResponseDto?> UpdateAsync(int id, CategoriaUpdateDto dto)
    {
        var firebaseUid = dto.FirebaseUid.Trim();
        await EnsureUsuarioExistsAsync(firebaseUid);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = await _context.Categorias
                .FirstOrDefaultAsync(c => c.IdCategoria == id && c.FirebaseUid == firebaseUid);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            entity.Nombre = dto.Nombre.Trim();
            entity.Tipo = dto.Tipo.Trim();
            entity.Descripcion = dto.Descripcion?.Trim();
            entity.Activa = dto.Activa;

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
            var entity = await _context.Categorias
                .FirstOrDefaultAsync(c => c.IdCategoria == id && c.FirebaseUid == firebaseUid);
            if (entity is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            var hasRelations = await _context.Movimientos.AnyAsync(m => m.IdCategoria == id)
                || await _context.Presupuestos.AnyAsync(p => p.IdCategoria == id);

            if (hasRelations)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la categoría porque tiene movimientos o presupuestos asociados.");
            }

            _context.Categorias.Remove(entity);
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

    private static CategoriaResponseDto MapToResponse(Categoria entity) => new()
    {
        IdCategoria = entity.IdCategoria,
        FirebaseUid = entity.FirebaseUid ?? string.Empty,
        Nombre = entity.Nombre,
        Tipo = entity.Tipo,
        Descripcion = entity.Descripcion,
        Activa = entity.Activa
    };
}
