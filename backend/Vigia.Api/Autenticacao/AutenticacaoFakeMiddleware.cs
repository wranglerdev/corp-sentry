using System.Security.Claims;
using Microsoft.Extensions.Options;
using Vigia.Infra;

namespace Vigia.Api.Autenticacao;

/// <summary>
/// SIMULAÇÃO DE WINDOWS AUTH PARA DEV (LINUX). Injeta um usuário fixo (Vigia:UsuarioFake)
/// como identidade autenticada. NÃO USE NO CORPORATIVO — veja docs/windows-auth.md.
/// </summary>
public sealed class AutenticacaoFakeMiddleware(RequestDelegate next, IOptions<OpcoesVigia> opcoes)
{
    private readonly string _usuario = opcoes.Value.UsuarioFake;

    public async Task Invoke(HttpContext ctx)
    {
        if (ctx.User.Identity?.IsAuthenticated != true && !string.IsNullOrWhiteSpace(_usuario))
        {
            var identidade = new ClaimsIdentity([new Claim(ClaimTypes.Name, _usuario)], "Fake");
            ctx.User = new ClaimsPrincipal(identidade);
        }
        await next(ctx);
    }
}
