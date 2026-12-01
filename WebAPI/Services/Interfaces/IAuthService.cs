using WebAPI.DTOs.Auth;

namespace WebAPI.Services.Interfaces;

public interface IAuthService
{
    Task<UsuarioResponseDto> LoginOrRegisterAsync(GoogleAuthDto dto);
}
