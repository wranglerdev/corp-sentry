using Vigia.Api.Contratos;
using Vigia.Core.Abstracoes;
using Vigia.Core.Modelos;
using Vigia.Core.Regras;

namespace Vigia.Api.Endpoints;

public static class EndpointsVigia
{
    public static void MapearEndpointsVigia(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        // ---- Saúde (aberto) ----
        api.MapGet("/saude", () => Results.Ok(new { status = "ok", em = DateTime.UtcNow }))
           .AllowAnonymous();

        // ---- Ingestão (aberta na intranet) ----
        api.MapPost("/eventos", async (EventoEntradaDto dto, IRepositorioEventos repo, CancellationToken ct) =>
        {
            var validacao = ValidadorEvento.Validar(dto);
            if (!validacao.Valido)
                return Results.BadRequest(new { erros = validacao.Erros });

            var id = await repo.Inserir(FabricaEvento.Criar(dto, DateTime.UtcNow), ct);
            return Results.Created($"/api/eventos/{id}", new { id });
        }).AllowAnonymous();

        api.MapPost("/eventos/lote", async (List<EventoEntradaDto> lote, IRepositorioEventos repo, CancellationToken ct) =>
        {
            var erros = new List<object>();
            for (var i = 0; i < lote.Count; i++)
            {
                var v = ValidadorEvento.Validar(lote[i]);
                if (!v.Valido) erros.Add(new { indice = i, erros = v.Erros });
            }
            if (erros.Count > 0) return Results.BadRequest(new { erros });

            var agora = DateTime.UtcNow;
            var eventos = lote.Select(d => FabricaEvento.Criar(d, agora)).ToList();
            await repo.InserirLote(eventos, ct);
            return Results.Ok(new { recebidos = eventos.Count });
        }).AllowAnonymous();

        // ---- Consulta (protegida por Windows Auth) ----
        var seguro = api.MapGroup("").RequireAuthorization();

        seguro.MapGet("/eventos", async ([AsParameters] FiltroConsulta q, IRepositorioEventos repo, CancellationToken ct) =>
        {
            var pagina = await repo.Consultar(q.ParaFiltro(), ct);
            var itens = pagina.Itens.Select(MapeadorEvento.ParaResumo).ToList();
            return Results.Ok(new PaginaResultado<EventoResumoDto>(itens, pagina.Total, pagina.Pagina, pagina.TamanhoPagina));
        });

        seguro.MapGet("/eventos/{id:long}", async (long id, IRepositorioEventos repo, CancellationToken ct) =>
        {
            var evento = await repo.ObterPorId(id, ct);
            return evento is null ? Results.NotFound() : Results.Ok(MapeadorEvento.ParaDetalhe(evento));
        });

        seguro.MapGet("/sistemas", (IRepositorioEventos repo, CancellationToken ct) => repo.ListarSistemas(ct));
        seguro.MapGet("/hosts", (IRepositorioEventos repo, CancellationToken ct) => repo.ListarHosts(ct));

        seguro.MapGet("/resumo", async ([AsParameters] FiltroConsulta q, IRepositorioEventos repo, CancellationToken ct) =>
            Results.Ok(await repo.ResumoPorNivel(q.ParaFiltro(), ct)));

        seguro.MapGet("/usuario-atual", (IProvedorIdentidade identidade) =>
            Results.Ok(new { usuario = identidade.UsuarioAtual }));
    }
}
