using System.ComponentModel.DataAnnotations;

namespace C3.Core.DTOs;

public class CreateClienteDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool EsSocioClub { get; set; }
}
