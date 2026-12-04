using System.ComponentModel.DataAnnotations;

namespace C3.Core.DTOs;

public class CreateEnvioDto
{
    [Required]
    [StringLength(50)]
    public string Empresa { get; set; } = string.Empty;

    [Range(0.0, 9999.99)]
    public decimal Coste { get; set; }

    public bool Entregado { get; set; }

    [Range(1, int.MaxValue)]
    public int PedidoId { get; set; }
}
