namespace Vigia.Core.Modelos;

/// <summary>
/// Uma ação registrada na trilha do usuário (o "session replay" leve).
/// Ex.: navegação de rota, clique, chamada de rede, log de console.
/// </summary>
public sealed record Breadcrumb(
    DateTime Em,
    string Tipo,
    string Mensagem,
    string? Detalhe = null);
