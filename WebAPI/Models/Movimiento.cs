using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models;

public class Movimiento
{
    [Key]
    public int IdMovimiento { get; set; }

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    public int IdCategoria { get; set; }

    [Required(ErrorMessage = "La cuenta es obligatoria.")]
    public int IdCuenta { get; set; }

    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [MaxLength(128)]
    public string FirebaseUid { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción no puede superar 250 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "El monto debe ser mayor a 0.")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El tipo no puede superar 50 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [ForeignKey(nameof(IdCategoria))]
    public Categoria? Categoria { get; set; }

    [ForeignKey(nameof(IdCuenta))]
    public Cuenta? Cuenta { get; set; }


    [ForeignKey(nameof(FirebaseUid))]
    public Usuario? Usuario { get; set; }
}
