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

    [HttpGet("resumen")]
    public async Task<ActionResult<DashboardResumenDto>> GetResumen()
    {
        var resumen = await _service.GetResumenAsync();
        return Ok(resumen);
    }
}
