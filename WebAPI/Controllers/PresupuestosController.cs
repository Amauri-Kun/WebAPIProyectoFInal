using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Presupuesto;
using WebAPI.Services.Interfaces;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PresupuestosController : ControllerBase
{
    private readonly IPresupuestoService _service;

    public PresupuestosController(IPresupuestoService service)
    {
        _service = service;
    }

    [HttpGet("/api/usuario/{firebaseUid}/Presupuestos")]
    public async Task<ActionResult<IEnumerable<PresupuestoResponseDto>>> GetAll(string firebaseUid)
    {
        try
        {
            var items = await _service.GetAllAsync(firebaseUid);
            return Ok(items);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("/api/usuario/{firebaseUid}/Presupuestos/vs-gasto")]
    public async Task<ActionResult<IEnumerable<PresupuestoVsGastoDto>>> GetVsGasto(
        string firebaseUid,
        [FromQuery] int? mes = null,
        [FromQuery] int? anio = null)
    {
        try
        {
            var items = await _service.GetVsGastoAsync(firebaseUid, mes, anio);
            return Ok(items);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("/api/usuario/{firebaseUid}/Presupuestos/{id:int}")]
    public async Task<ActionResult<PresupuestoResponseDto>> GetById(string firebaseUid, int id)
    {
        try
        {
            var item = await _service.GetByIdAsync(firebaseUid, id);
            if (item is null)
            {
                return NotFound();
            }

            return Ok(item);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<PresupuestoResponseDto>> Create([FromBody] PresupuestoCreateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { firebaseUid = created.FirebaseUid, id = created.IdPresupuesto },
                created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PresupuestoResponseDto>> Update(int id, [FromBody] PresupuestoUpdateDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (updated is null)
            {
                return NotFound();
            }

            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] string firebaseUid)
    {
        if (string.IsNullOrWhiteSpace(firebaseUid))
        {
            return BadRequest(new { message = "El parámetro firebaseUid es obligatorio." });
        }

        try
        {
            var deleted = await _service.DeleteAsync(firebaseUid, id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
