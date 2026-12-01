using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Auth;
using WebAPI.Services.Interfaces;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("google")]
    public async Task<ActionResult<UsuarioResponseDto>> Google([FromBody] GoogleAuthDto dto)
    {
        try
        {
            var usuario = await _service.LoginOrRegisterAsync(dto);
            return Ok(usuario);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
