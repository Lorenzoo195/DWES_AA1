using System.ComponentModel.DataAnnotations;

namespace C3.Core.DTOs;

public class CreatePrendaDto
{
    [Required]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public string Categoria { get; set; } = string.Empty;

    [Range(0.01, 9999.99)]
    public decimal Precio { get; set; }

    [Range(0, 10000)]
    public int Stock { get; set; }

    public bool EsImpermeable { get; set; }
}
