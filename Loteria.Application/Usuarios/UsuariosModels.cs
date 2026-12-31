namespace Loteria.Application.Usuarios;

public record EntrarRequest(string Login, string Senha);

public record SessaoResponse(string Token, DateTime ExpiraEm, string Login, string Perfil);

public record CriarUsuarioRequest(string Login, string Senha, bool Admin);

public record AlterarSenhaRequest(string SenhaAtual, string NovaSenha);

public record UsuarioResponse(int Id, string Login, string Perfil);

/// <summary>Regra de usuário violada; a mensagem pode ser exibida na tela.</summary>
public class UsuarioException(string message) : Exception(message);
