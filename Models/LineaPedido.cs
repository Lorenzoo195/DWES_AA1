using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

public class LineaPedido
{
    public int Id { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    public int PrendaId { get; set; }
    public Prenda? Prenda { get; set; }
}
