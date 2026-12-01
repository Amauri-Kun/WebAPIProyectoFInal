using WebAPI.DTOs.Presupuesto;

namespace WebAPI.Services.Interfaces;

public interface IPresupuestoService
{
    Task<IEnumerable<PresupuestoResponseDto>> GetAllAsync(string firebaseUid);
    Task<PresupuestoResponseDto?> GetByIdAsync(string firebaseUid, int id);
    Task<IEnumerable<PresupuestoVsGastoDto>> GetVsGastoAsync(string firebaseUid, int? mes = null, int? anio = null);
    Task<PresupuestoResponseDto> CreateAsync(PresupuestoCreateDto dto);
    Task<PresupuestoResponseDto?> UpdateAsync(int id, PresupuestoUpdateDto dto);
    Task<bool> DeleteAsync(string firebaseUid, int id);
}
