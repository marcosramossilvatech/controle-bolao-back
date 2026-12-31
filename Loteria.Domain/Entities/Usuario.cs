using System.ComponentModel.DataAnnotations;

namespace Loteria.Domain.Entities;

public static class Perfis
{
    public const string Admin = "ADMIN";
    public const string Comum = "COMUM";
}

public class Usuario
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Login { get; set; } = string.Empty; // Sempre em minúsculas

    [Required, MaxLength(200)]
    public string SenhaHash { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Perfil { get; set; } = Perfis.Comum;
}
