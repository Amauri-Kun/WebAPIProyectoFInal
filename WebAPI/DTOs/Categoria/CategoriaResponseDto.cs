namespace WebAPI.DTOs.Categoria;

public class CategoriaResponseDto
{
    public int IdCategoria { get; set; }
    public string FirebaseUid { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activa { get; set; }
}
