using WebAPI.DTOs.Categoria;

namespace WebAPI.Services.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllAsync();
    Task<CategoriaResponseDto?> GetByIdAsync(int id);
    Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto);
    Task<CategoriaResponseDto?> UpdateAsync(int id, CategoriaUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
