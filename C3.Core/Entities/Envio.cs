namespace C3.Core.Entities;

public class Envio : EntityBase
{
    public string Empresa { get; set; } = string.Empty;
    public DateTime FechaEnvio { get; set; } = DateTime.Now;
    public decimal Coste { get; set; }
    public bool Entregado { get; set; } = false;
    public int PedidoId { get; set; }
}
