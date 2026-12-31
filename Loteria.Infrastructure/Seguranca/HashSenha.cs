using Loteria.Application.Interfaces;
using Loteria.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Loteria.Infrastructure.Seguranca;

public class HashSenha : IHashSenha
{
    // O PasswordHasher não usa os dados do usuário; o parâmetro existe só por contrato
    private static readonly Usuario SemUsuario = new();
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Gerar(string senha) => _hasher.HashPassword(SemUsuario, senha);

    public bool Conferir(string hash, string senha) =>
        _hasher.VerifyHashedPassword(SemUsuario, hash, senha) != PasswordVerificationResult.Failed;
}
