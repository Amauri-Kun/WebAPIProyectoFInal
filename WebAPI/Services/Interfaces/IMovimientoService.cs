using WebAPI.DTOs.Movimiento;

namespace WebAPI.Services.Interfaces;

public interface IMovimientoService
{
    Task<IEnumerable<MovimientoResponseDto>> GetAllAsync();
    Task<MovimientoResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<MovimientoConCategoriaDto>> GetConCategoriaAsync();
    Task<MovimientoResponseDto> CreateAsync(MovimientoCreateDto dto);
    Task<MovimientoResponseDto?> UpdateAsync(int id, MovimientoUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<MovimientoConCategoriaDto>> GetByMonthAsync(int mes, int anio, string? tipo);
}
