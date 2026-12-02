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

    [HttpGet("/api/usuario/{firebaseUid}/Movimientos")]
    public async Task<ActionResult<IEnumerable<MovimientoResponseDto>>> GetAll(
        string firebaseUid,
        [FromQuery] string? nombre)
    {
        try
        {
            var items = await _service.GetAllAsync(firebaseUid, nombre);
            return Ok(items);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("/api/usuario/{firebaseUid}/Movimientos/con-categoria")]
    public async Task<ActionResult<IEnumerable<MovimientoConCategoriaDto>>> GetConCategoria(
        string firebaseUid,
        [FromQuery] string? nombre)
    {
        try
        {
            var items = await _service.GetConCategoriaAsync(firebaseUid, nombre);
            return Ok(items);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("/api/usuario/{firebaseUid}/Movimientos/mes")]
    public async Task<ActionResult<IEnumerable<MovimientoConCategoriaDto>>> GetByMonth(
        string firebaseUid,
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

        try
        {
            var items = await _service.GetByMonthAsync(firebaseUid, mes, anio, tipo);
            return Ok(items);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("/api/usuario/{firebaseUid}/Movimientos/{id:int}")]
    public async Task<ActionResult<MovimientoResponseDto>> GetById(string firebaseUid, int id)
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
    public async Task<ActionResult<MovimientoResponseDto>> Create([FromBody] MovimientoCreateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { firebaseUid = created.FirebaseUid, id = created.IdMovimiento },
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
