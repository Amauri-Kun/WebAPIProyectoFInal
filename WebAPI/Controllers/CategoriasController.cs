using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Categoria;
using WebAPI.Services.Interfaces;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet("/api/usuario/{firebaseUid}/Categorias")]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> GetAll(string firebaseUid)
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

    [HttpGet("/api/usuario/{firebaseUid}/Categorias/{id:int}")]
    public async Task<ActionResult<CategoriaResponseDto>> GetById(string firebaseUid, int id)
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
    public async Task<ActionResult<CategoriaResponseDto>> Create([FromBody] CategoriaCreateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { firebaseUid = created.FirebaseUid, id = created.IdCategoria },
                created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaResponseDto>> Update(int id, [FromBody] CategoriaUpdateDto dto)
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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
