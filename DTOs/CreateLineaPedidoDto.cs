using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class CreateLineaPedidoDto
{
    [Range(1, 1000)]
    public int Cantidad { get; set; }

    [Range(0.01, 99999.99)]
    public decimal PrecioUnitario { get; set; }

    [Range(1, int.MaxValue)]
    public int PedidoId { get; set; }

    [Range(1, int.MaxValue)]
    public int PrendaId { get; set; }
}
