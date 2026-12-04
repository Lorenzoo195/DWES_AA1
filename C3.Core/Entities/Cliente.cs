namespace C3.Core.Entities;

public class Cliente : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EsSocioClub { get; set; } = false;
}
