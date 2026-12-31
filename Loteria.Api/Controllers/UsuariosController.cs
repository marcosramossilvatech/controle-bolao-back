using Loteria.Application.Usuarios;
using Loteria.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Loteria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Perfis.Admin)]
public class UsuariosController(UsuariosService usuarios) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UsuarioResponse>>> Get() => Ok(await usuarios.ListarAsync());

    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> Post(CriarUsuarioRequest request)
    {
        try
        {
            return Ok(await usuarios.CriarAsync(request));
        }
        catch (UsuarioException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await usuarios.ExcluirAsync(id, User.ObterUsuarioId());
            return NoContent();
        }
        catch (UsuarioException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
