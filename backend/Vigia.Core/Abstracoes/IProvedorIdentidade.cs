namespace Vigia.Core.Abstracoes;

/// <summary>
/// Fornece o usuário autenticado da requisição atual. No corporativo vem do Windows Auth
/// (Negotiate); em dev (Linux) vem de uma identidade simulada por configuração.
/// </summary>
public interface IProvedorIdentidade
{
    /// <summary>Nome do usuário logado (ex.: DOMINIO\\usuario) ou null se anônimo.</summary>
    string? UsuarioAtual { get; }
}
