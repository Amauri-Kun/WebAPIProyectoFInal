using WebAPI.DTOs.Cuenta;

namespace WebAPI.Services.Interfaces;

public interface ICuentaService
{
    Task<IEnumerable<CuentaResponseDto>> GetAllAsync(string firebaseUid);
    Task<CuentaResponseDto?> GetByIdAsync(string firebaseUid, int id);
    Task<CuentaResponseDto> CreateAsync(CuentaCreateDto dto);
    Task<CuentaResponseDto?> UpdateAsync(int id, CuentaUpdateDto dto);
    Task<bool> DeleteAsync(string firebaseUid, int id);
}
