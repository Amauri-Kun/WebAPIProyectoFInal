using WebAPI.DTOs.Movimiento;

namespace WebAPI.Services.Interfaces;

public interface IMovimientoService
{
    Task<IEnumerable<MovimientoResponseDto>> GetAllAsync(string firebaseUid, string? nombre = null);
    Task<MovimientoResponseDto?> GetByIdAsync(string firebaseUid, int id);
    Task<IEnumerable<MovimientoConCategoriaDto>> GetConCategoriaAsync(string firebaseUid, string? nombre = null);
    Task<IEnumerable<MovimientoConCategoriaDto>> GetByMonthAsync(string firebaseUid, int mes, int anio, string? tipo);
    Task<MovimientoResponseDto> CreateAsync(MovimientoCreateDto dto);
    Task<MovimientoResponseDto?> UpdateAsync(int id, MovimientoUpdateDto dto);
    Task<bool> DeleteAsync(string firebaseUid, int id);
}
