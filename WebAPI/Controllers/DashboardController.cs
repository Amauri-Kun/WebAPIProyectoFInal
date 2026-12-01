using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Dashboard;
using WebAPI.Services.Interfaces;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet("/api/usuario/{firebaseUid}/Dashboard/resumen")]
    public async Task<ActionResult<DashboardResumenDto>> GetResumen(string firebaseUid)
    {
        try
        {
            var resumen = await _service.GetResumenAsync(firebaseUid);
            return Ok(resumen);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
