using Loteria.Application.Interfaces;
using Loteria.Domain.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Loteria.Infrastructure.Seguranca;

public class GeradorToken(SymmetricSecurityKey chave) : IGeradorToken
{
    public const string ClaimId = "sub";
    public const string ClaimPerfil = "perfil";
    private static readonly TimeSpan Validade = TimeSpan.FromHours(12);

    public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
    {
        var expiraEm = DateTime.UtcNow.Add(Validade);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                [ClaimId] = usuario.Id.ToString(),
                [ClaimPerfil] = usuario.Perfil
            },
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        });
        return (token, expiraEm);
    }
}
