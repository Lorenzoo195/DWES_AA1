namespace C3.Core.Entities;

public class Pedido : EntityBase
{
    public string Codigo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.Now;
    public decimal Total { get; set; } = 0m;
    public bool Pagado { get; set; } = false;
    public int ClienteId { get; set; }
}
