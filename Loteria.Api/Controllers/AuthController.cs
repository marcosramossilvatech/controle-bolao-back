using Loteria.Application.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Loteria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(Autenticacao.LimiteLogin)]
public class AuthController(UsuariosService usuarios) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("entrar")]
    public async Task<ActionResult<SessaoResponse>> Entrar(EntrarRequest request)
    {
        var sessao = await usuarios.EntrarAsync(request);
        return sessao is null ? Unauthorized(new { message = "Usuário ou senha incorretos." }) : Ok(sessao);
    }

    [HttpPut("senha")]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaRequest request)
    {
        try
        {
            await usuarios.AlterarSenhaAsync(User.ObterUsuarioId(), request);
            return NoContent();
        }
        catch (UsuarioException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
