using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Loteria.Application.Interfaces;
using Loteria.Application.Usuarios;
using Loteria.Infrastructure.Repositories;
using Loteria.Infrastructure.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;

namespace Loteria.Api;

public static class Autenticacao
{
    public const string LimiteLogin = "login";

    public static void AddAutenticacao(this WebApplicationBuilder builder)
    {
        var chave = new SymmetricSecurityKey(ObterChave(builder.Configuration["Jwt:Chave"]));
        var services = builder.Services;

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddSingleton<IHashSenha, HashSenha>();
        services.AddSingleton<IGeradorToken>(new GeradorToken(chave));
        services.AddScoped<UsuariosService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                IssuerSigningKey = chave,
                ValidateIssuer = false,
                ValidateAudience = false,
                RoleClaimType = GeradorToken.ClaimPerfil,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
            options.Events = new JwtBearerEvents { OnTokenValidated = ConferirUsuarioAtual };
        });

        // Tudo exige login, exceto o que for marcado com [AllowAnonymous]
        services.AddAuthorization(options =>
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        // A API fica atrás do proxy do Easypanel: usa o IP que ele informa, para limitar por visitante
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
            options.KnownNetworks.Clear();
            options.KnownProxies.Clear();
        });
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(LimiteLogin, http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
        });
    }

    public static int ObterUsuarioId(this System.Security.Claims.ClaimsPrincipal usuario) =>
        int.Parse(usuario.FindFirst(GeradorToken.ClaimId)!.Value);

    // Sem chave configurada, usa uma aleatória: seguro, mas todos precisam entrar de novo a cada reinício
    private static byte[] ObterChave(string? configurada)
    {
        if (string.IsNullOrWhiteSpace(configurada)) return RandomNumberGenerator.GetBytes(32);

        var bytes = Encoding.UTF8.GetBytes(configurada);
        if (bytes.Length < 32)
            throw new InvalidOperationException("Jwt:Chave precisa ter pelo menos 32 caracteres.");
        return bytes;
    }

    // Um usuário excluído ou que mudou de perfil perde o acesso na hora, sem esperar o token expirar
    private static async Task ConferirUsuarioAtual(TokenValidatedContext contexto)
    {
        var usuarios = contexto.HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>();
        var usuario = await usuarios.GetByIdAsync(contexto.Principal!.ObterUsuarioId());
        if (usuario is null || !contexto.Principal!.IsInRole(usuario.Perfil))
            contexto.Fail("Usuário sem acesso.");
    }
}
