using WebAPI.DTOs.Cuenta;

namespace WebAPI.Services.Interfaces;

public interface ICuentaService
{
    Task<IEnumerable<CuentaResponseDto>> GetAllAsync();
    Task<CuentaResponseDto?> GetByIdAsync(int id);
    Task<CuentaResponseDto> CreateAsync(CuentaCreateDto dto);
    Task<CuentaResponseDto?> UpdateAsync(int id, CuentaUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
