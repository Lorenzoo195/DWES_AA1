namespace C3.Core.Entities;

public class LineaPedido : EntityBase
{
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int PedidoId { get; set; }
    public int PrendaId { get; set; }
}
