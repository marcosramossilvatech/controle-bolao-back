using Loteria.Domain.Entities;

namespace Loteria.Application.Interfaces;

public interface IHashSenha
{
    string Gerar(string senha);
    bool Conferir(string hash, string senha);
}

public interface IGeradorToken
{
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario);
}
