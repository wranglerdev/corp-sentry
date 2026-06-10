using Vigia.Core.Modelos;

namespace Vigia.Core.Abstracoes;

/// <summary>Acesso aos eventos persistidos.</summary>
public interface IRepositorioEventos
{
    Task<long> Inserir(Evento evento, CancellationToken ct = default);
    Task InserirLote(IEnumerable<Evento> eventos, CancellationToken ct = default);
    Task<PaginaResultado<Evento>> Consultar(FiltroEventos filtro, CancellationToken ct = default);
    Task<Evento?> ObterPorId(long id, CancellationToken ct = default);
    Task<IReadOnlyList<string>> ListarSistemas(CancellationToken ct = default);
    Task<IReadOnlyList<string>> ListarHosts(CancellationToken ct = default);
    Task<IReadOnlyList<ResumoNivel>> ResumoPorNivel(FiltroEventos filtro, CancellationToken ct = default);

    /// <summary>Remove eventos com OcorridoEm anterior à data de corte. Retorna a quantidade removida.</summary>
    Task<int> RemoverAnterioresA(DateTime corte, CancellationToken ct = default);

    /// <summary>Garante que a tabela exista (usado opcionalmente no startup em dev).</summary>
    Task GarantirEsquema(CancellationToken ct = default);
}
