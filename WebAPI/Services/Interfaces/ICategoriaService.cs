using WebAPI.DTOs.Categoria;

namespace WebAPI.Services.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllAsync(string firebaseUid);
    Task<CategoriaResponseDto?> GetByIdAsync(string firebaseUid, int id);
    Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto);
    Task<CategoriaResponseDto?> UpdateAsync(int id, CategoriaUpdateDto dto);
    Task<bool> DeleteAsync(string firebaseUid, int id);
}
