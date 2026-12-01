using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models;

public class Presupuesto
{
    [Key]
    public int IdPresupuesto { get; set; }

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    public int IdCategoria { get; set; }

    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [MaxLength(128)]
    public string FirebaseUid { get; set; } = string.Empty;

    [Required(ErrorMessage = "El límite es obligatorio.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "El límite debe ser mayor a 0.")]
    public decimal Limite { get; set; }

    [Required(ErrorMessage = "El mes es obligatorio.")]
    [Range(1, 12, ErrorMessage = "El mes debe estar entre 1 y 12.")]
    public int Mes { get; set; }

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Range(2000, 2100, ErrorMessage = "El año debe estar entre 2000 y 2100.")]
    public int Anio { get; set; }

    [ForeignKey(nameof(IdCategoria))]
    public Categoria? Categoria { get; set; }

    [ForeignKey(nameof(FirebaseUid))]
    public Usuario? Usuario { get; set; }
}
