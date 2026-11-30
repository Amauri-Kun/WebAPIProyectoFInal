using WebAPI.DTOs.Presupuesto;

namespace WebAPI.Services.Interfaces;

public interface IPresupuestoService
{
    Task<IEnumerable<PresupuestoResponseDto>> GetAllAsync();
    Task<PresupuestoResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<PresupuestoVsGastoDto>> GetVsGastoAsync(int? mes = null, int? anio = null);
    Task<PresupuestoResponseDto> CreateAsync(PresupuestoCreateDto dto);
    Task<PresupuestoResponseDto?> UpdateAsync(int id, PresupuestoUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
