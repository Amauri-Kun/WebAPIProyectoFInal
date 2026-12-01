using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class Usuario
    {
    [Key]
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "El identificador de Firebase es obligatorio.")]
    [MaxLength(128)]
    public string FirebaseUid { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [MaxLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();

    public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();

    public ICollection<Presupuesto> Presupuestos { get; set; } = new List<Presupuesto>();
    }
}