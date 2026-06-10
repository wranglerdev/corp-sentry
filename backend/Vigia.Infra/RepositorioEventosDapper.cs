using Dapper;
using Microsoft.Data.SqlClient;
using Vigia.Core.Abstracoes;
using Vigia.Core.Modelos;
using Vigia.Core.Regras;

namespace Vigia.Infra;

/// <summary>Repositório de eventos sobre MSSQL via Dapper. Nome da tabela vem da config.</summary>
public sealed class RepositorioEventosDapper : IRepositorioEventos
{
    private readonly string _conexao;
    private readonly string _tabela;

    public RepositorioEventosDapper(string conexao, string nomeTabela)
    {
        GeradorScriptSql.GarantirNomeValido(nomeTabela); // protege contra injeção via config
        _conexao = conexao;
        _tabela = nomeTabela;
    }

    private const string Colunas =
        "[Sistema],[Host],[Ambiente],[Nivel],[Mensagem],[ExcecaoTipo],[StackTrace]," +
        "[Url],[UsuarioApp],[SessaoId],[Breadcrumbs],[DadosExtras],[OcorridoEm],[RecebidoEm]";

    private const string Valores =
        "@Sistema,@Host,@Ambiente,@Nivel,@Mensagem,@ExcecaoTipo,@StackTrace," +
        "@Url,@UsuarioApp,@SessaoId,@Breadcrumbs,@DadosExtras,@OcorridoEm,@RecebidoEm";

    private SqlConnection Conexao() => new(_conexao);

    public async Task<long> Inserir(Evento evento, CancellationToken ct = default)
    {
        await using var con = Conexao();
        var sql = $"INSERT INTO [dbo].[{_tabela}] ({Colunas}) OUTPUT INSERTED.[Id] VALUES ({Valores});";
        return await con.ExecuteScalarAsync<long>(new CommandDefinition(sql, evento, cancellationToken: ct));
    }

    public async Task InserirLote(IEnumerable<Evento> eventos, CancellationToken ct = default)
    {
        await using var con = Conexao();
        var sql = $"INSERT INTO [dbo].[{_tabela}] ({Colunas}) VALUES ({Valores});";
        await con.ExecuteAsync(new CommandDefinition(sql, eventos, cancellationToken: ct));
    }

    public async Task<PaginaResultado<Evento>> Consultar(FiltroEventos filtro, CancellationToken ct = default)
    {
        filtro.Normalizar();
        var f = ConstrutorFiltroSql.Construir(filtro);
        var p = ParametrosDe(f);
        p.Add("deslocamento", filtro.Deslocamento);
        p.Add("tamanho", filtro.TamanhoPagina);

        var sql = $"""
            SELECT COUNT(*) FROM [dbo].[{_tabela}] {f.Where};
            SELECT [Id],{Colunas} FROM [dbo].[{_tabela}] {f.Where}
            ORDER BY [OcorridoEm] DESC
            OFFSET @deslocamento ROWS FETCH NEXT @tamanho ROWS ONLY;
            """;

        await using var con = Conexao();
        using var grade = await con.QueryMultipleAsync(new CommandDefinition(sql, p, cancellationToken: ct));
        var total = await grade.ReadSingleAsync<long>();
        var itens = (await grade.ReadAsync<Evento>()).AsList();
        return new PaginaResultado<Evento>(itens, total, filtro.Pagina, filtro.TamanhoPagina);
    }

    public async Task<Evento?> ObterPorId(long id, CancellationToken ct = default)
    {
        await using var con = Conexao();
        var sql = $"SELECT [Id],{Colunas} FROM [dbo].[{_tabela}] WHERE [Id] = @id;";
        return await con.QuerySingleOrDefaultAsync<Evento>(new CommandDefinition(sql, new { id }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<string>> ListarSistemas(CancellationToken ct = default)
    {
        await using var con = Conexao();
        var sql = $"SELECT DISTINCT [Sistema] FROM [dbo].[{_tabela}] ORDER BY [Sistema];";
        return (await con.QueryAsync<string>(new CommandDefinition(sql, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<string>> ListarHosts(CancellationToken ct = default)
    {
        await using var con = Conexao();
        var sql = $"SELECT DISTINCT [Host] FROM [dbo].[{_tabela}] ORDER BY [Host];";
        return (await con.QueryAsync<string>(new CommandDefinition(sql, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<ResumoNivel>> ResumoPorNivel(FiltroEventos filtro, CancellationToken ct = default)
    {
        var f = ConstrutorFiltroSql.Construir(filtro);
        var sql = $"""
            SELECT [Nivel] AS Nivel, COUNT(*) AS Quantidade
            FROM [dbo].[{_tabela}] {f.Where}
            GROUP BY [Nivel];
            """;
        await using var con = Conexao();
        return (await con.QueryAsync<ResumoNivel>(new CommandDefinition(sql, ParametrosDe(f), cancellationToken: ct))).AsList();
    }

    public async Task<int> RemoverAnterioresA(DateTime corte, CancellationToken ct = default)
    {
        await using var con = Conexao();
        var sql = $"DELETE FROM [dbo].[{_tabela}] WHERE [OcorridoEm] < @corte;";
        return await con.ExecuteAsync(new CommandDefinition(sql, new { corte }, cancellationToken: ct));
    }

    public async Task GarantirEsquema(CancellationToken ct = default)
    {
        await using var con = Conexao();
        await con.ExecuteAsync(new CommandDefinition(GeradorScriptSql.Gerar(_tabela), cancellationToken: ct));
    }

    private static DynamicParameters ParametrosDe(FiltroSql f)
    {
        var p = new DynamicParameters();
        foreach (var (chave, valor) in f.Parametros)
            p.Add(chave, valor);
        return p;
    }
}
