namespace Vigia.Api.Autenticacao;

/// <summary>Adiciona o header "X-Usuario-Autenticado" com quem está logado em toda resposta.</summary>
public sealed class HeaderUsuarioMiddleware(RequestDelegate next)
{
    public const string Header = "X-Usuario-Autenticado";

    public Task Invoke(HttpContext ctx)
    {
        ctx.Response.OnStarting(() =>
        {
            var nome = ctx.User.Identity?.Name;
            if (!string.IsNullOrWhiteSpace(nome))
                ctx.Response.Headers[Header] = nome;
            return Task.CompletedTask;
        });
        return next(ctx);
    }
}
