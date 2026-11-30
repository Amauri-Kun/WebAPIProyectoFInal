using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Movimiento;
using WebAPI.Services.Interfaces;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientosController : ControllerBase
{
    private readonly IMovimientoService _service;

    public MovimientosController(IMovimientoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovimientoResponseDto>>> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("con-categoria")]
    public async Task<ActionResult<IEnumerable<MovimientoConCategoriaDto>>> GetConCategoria()
    {
        var items = await _service.GetConCategoriaAsync();
        return Ok(items);
    }

    [HttpGet("mes")]
    public async Task<ActionResult<IEnumerable<MovimientoConCategoriaDto>>> GetByMonth(
        [FromQuery] int mes,
        [FromQuery] int anio,
        [FromQuery] string? tipo)
    {
        if (mes < 1 || mes > 12)
        {
            return BadRequest(new { message = "El mes debe estar entre 1 y 12." });
        }

        if (anio < 2000)
        {
            return BadRequest(new { message = "El año no es válido." });
        }

        var tiposPermitidos = new[] { "Ingreso", "Gasto", "Ahorro" };

        if (!string.IsNullOrWhiteSpace(tipo) &&
            !tiposPermitidos.Contains(tipo, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "El tipo debe ser Ingreso, Gasto o Ahorro."
            });
        }

        var items = await _service.GetByMonthAsync(mes, anio, tipo);

        return Ok(items);
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovimientoResponseDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<MovimientoResponseDto>> Create([FromBody] MovimientoCreateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.IdMovimiento }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MovimientoResponseDto>> Update(int id, [FromBody] MovimientoUpdateDto dto)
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
