using Vigia.Core.Abstracoes;

namespace Vigia.Api.Autenticacao;

/// <summary>Lê o usuário autenticado do HttpContext (Windows Auth no corporativo, fake em dev).</summary>
public sealed class ProvedorIdentidadeHttp(IHttpContextAccessor acessor) : IProvedorIdentidade
{
    public string? UsuarioAtual
    {
        get
        {
            var nome = acessor.HttpContext?.User.Identity?.Name;
            return string.IsNullOrWhiteSpace(nome) ? null : nome;
        }
    }
}
