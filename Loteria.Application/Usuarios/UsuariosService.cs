using Loteria.Application.Interfaces;
using Loteria.Domain.Entities;

namespace Loteria.Application.Usuarios;

public class UsuariosService(IUsuarioRepository usuarios, IHashSenha hashSenha, IGeradorToken geradorToken)
{
    private const int TamanhoMinimoSenha = 8;
    private const int TamanhoMaximoLogin = 50;

    /// <summary>Devolve null quando o login ou a senha não conferem.</summary>
    public async Task<SessaoResponse?> EntrarAsync(EntrarRequest request)
    {
        var usuario = await usuarios.GetByLoginAsync(NormalizarLogin(request.Login));
        if (usuario is null)
        {
            // Gasta o mesmo tempo de uma conferência, para não revelar quais logins existem
            hashSenha.Gerar(request.Senha);
            return null;
        }

        if (!hashSenha.Conferir(usuario.SenhaHash, request.Senha)) return null;

        var (token, expiraEm) = geradorToken.Gerar(usuario);
        return new SessaoResponse(token, expiraEm, usuario.Login, usuario.Perfil);
    }

    public async Task<IReadOnlyList<UsuarioResponse>> ListarAsync() =>
        [.. (await usuarios.GetAllAsync()).Select(ParaResponse)];

    public async Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest request)
    {
        var login = NormalizarLogin(request.Login);
        if (login.Length == 0 || login.Length > TamanhoMaximoLogin || login.Any(char.IsWhiteSpace))
            throw new UsuarioException($"Informe um login sem espaços, com até {TamanhoMaximoLogin} caracteres.");
        ValidarSenha(request.Senha);

        if (await usuarios.GetByLoginAsync(login) is not null)
            throw new UsuarioException("Já existe um usuário com esse login.");

        var usuario = new Usuario
        {
            Login = login,
            SenhaHash = hashSenha.Gerar(request.Senha),
            Perfil = request.Admin ? Perfis.Admin : Perfis.Comum
        };
        await usuarios.CreateAsync(usuario);
        return ParaResponse(usuario);
    }

    public async Task ExcluirAsync(int id, int idSolicitante)
    {
        // Como só admin exclui, impedir a autoexclusão garante que sempre reste um admin
        if (id == idSolicitante)
            throw new UsuarioException("Você não pode excluir o seu próprio usuário.");

        if (await usuarios.GetByIdAsync(id) is { } usuario)
            await usuarios.DeleteAsync(usuario);
    }

    public async Task AlterarSenhaAsync(int id, AlterarSenhaRequest request)
    {
        var usuario = await usuarios.GetByIdAsync(id)
            ?? throw new UsuarioException("Usuário não encontrado.");

        if (!hashSenha.Conferir(usuario.SenhaHash, request.SenhaAtual))
            throw new UsuarioException("A senha atual não confere.");
        ValidarSenha(request.NovaSenha);

        usuario.SenhaHash = hashSenha.Gerar(request.NovaSenha);
        await usuarios.UpdateAsync(usuario);
    }

    /// <summary>Cria o primeiro admin. Não faz nada se já houver um; devolve false se faltar configuração.</summary>
    public async Task<bool> GarantirAdminInicialAsync(string? login, string? senha)
    {
        if ((await usuarios.GetAllAsync()).Any(u => u.Perfil == Perfis.Admin)) return true;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha)) return false;

        await CriarAsync(new CriarUsuarioRequest(login, senha, Admin: true));
        return true;
    }

    private static void ValidarSenha(string senha)
    {
        if (senha.Length < TamanhoMinimoSenha)
            throw new UsuarioException($"A senha precisa ter pelo menos {TamanhoMinimoSenha} caracteres.");
    }

    private static string NormalizarLogin(string login) => login.Trim().ToLowerInvariant();

    private static UsuarioResponse ParaResponse(Usuario u) => new(u.Id, u.Login, u.Perfil);
}
