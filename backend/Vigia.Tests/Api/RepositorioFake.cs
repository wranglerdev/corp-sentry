using Vigia.Core.Abstracoes;
using Vigia.Core.Modelos;

namespace Vigia.Tests.Api;

/// <summary>Repositório em memória para testes de API (dispensa MSSQL).</summary>
public sealed class RepositorioFake : IRepositorioEventos
{
    private readonly List<Evento> _eventos = [];
    private long _proximoId = 1;

    public Task<long> Inserir(Evento evento, CancellationToken ct = default)
    {
        evento.Id = _proximoId++;
        _eventos.Add(evento);
        return Task.FromResult(evento.Id);
    }

    public Task InserirLote(IEnumerable<Evento> eventos, CancellationToken ct = default)
    {
        foreach (var e in eventos) { e.Id = _proximoId++; _eventos.Add(e); }
        return Task.CompletedTask;
    }

    public Task<PaginaResultado<Evento>> Consultar(FiltroEventos filtro, CancellationToken ct = default)
    {
        filtro.Normalizar();
        IEnumerable<Evento> q = _eventos;
        if (!string.IsNullOrWhiteSpace(filtro.Sistema)) q = q.Where(e => e.Sistema == filtro.Sistema);
        if (!string.IsNullOrWhiteSpace(filtro.Host)) q = q.Where(e => e.Host == filtro.Host);
        if (!string.IsNullOrWhiteSpace(filtro.Nivel)) q = q.Where(e => e.Nivel == filtro.Nivel);
        if (filtro.DataInicio is { } i) q = q.Where(e => e.OcorridoEm >= i);
        if (filtro.DataFim is { } f) q = q.Where(e => e.OcorridoEm <= f);
        if (!string.IsNullOrWhiteSpace(filtro.Busca)) q = q.Where(e => e.Mensagem.Contains(filtro.Busca!));

        var lista = q.OrderByDescending(e => e.OcorridoEm).ToList();
        var pagina = lista.Skip(filtro.Deslocamento).Take(filtro.TamanhoPagina).ToList();
        return Task.FromResult(new PaginaResultado<Evento>(pagina, lista.Count, filtro.Pagina, filtro.TamanhoPagina));
    }

    public Task<Evento?> ObterPorId(long id, CancellationToken ct = default) =>
        Task.FromResult(_eventos.FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<string>> ListarSistemas(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<string>>(_eventos.Select(e => e.Sistema).Distinct().Order().ToList());

    public Task<IReadOnlyList<string>> ListarHosts(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<string>>(_eventos.Select(e => e.Host).Distinct().Order().ToList());

    public Task<IReadOnlyList<ResumoNivel>> ResumoPorNivel(FiltroEventos filtro, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<ResumoNivel>>(
            _eventos.GroupBy(e => e.Nivel).Select(g => new ResumoNivel(g.Key, g.Count())).ToList());

    public Task<int> RemoverAnterioresA(DateTime corte, CancellationToken ct = default)
    {
        var removidos = _eventos.RemoveAll(e => e.OcorridoEm < corte);
        return Task.FromResult(removidos);
    }

    public Task GarantirEsquema(CancellationToken ct = default) => Task.CompletedTask;
}
