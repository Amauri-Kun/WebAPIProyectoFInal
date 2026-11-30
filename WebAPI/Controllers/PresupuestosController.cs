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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PresupuestoResponseDto>>> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("vs-gasto")]
    public async Task<ActionResult<IEnumerable<PresupuestoVsGastoDto>>> GetVsGasto(
        [FromQuery] int? mes = null,
        [FromQuery] int? anio = null)
    {
        var items = await _service.GetVsGastoAsync(mes, anio);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PresupuestoResponseDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<PresupuestoResponseDto>> Create([FromBody] PresupuestoCreateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.IdPresupuesto }, created);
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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
