namespace C3.Core.Entities;

public class Prenda : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public bool EsImpermeable { get; set; } = false;
}
