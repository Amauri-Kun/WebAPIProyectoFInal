namespace WebAPI.DTOs.Auth;

public class UsuarioResponseDto
{
    public string FirebaseUid { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FotoUrl { get; set; }
    public DateTime FechaRegistro { get; set; }
}
