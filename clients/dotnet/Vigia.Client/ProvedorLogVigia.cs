using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Vigia.Client;

/// <summary>
/// Liga o Vigia ao ILogger padrão do .NET: logs no nível configurado (default Warning)
/// são reenviados para a API. Ignora categorias de framework para evitar ruído/recursão.
/// </summary>
public sealed class ProvedorLogVigia(IServiceProvider sp, IOptions<OpcoesVigiaClient> opcoes) : ILoggerProvider
{
    private readonly OpcoesVigiaClient _op = opcoes.Value;

    public ILogger CreateLogger(string categoria) => new LoggerVigia(categoria, sp, _op);

    public void Dispose() { }

    private sealed class LoggerVigia(string categoria, IServiceProvider sp, OpcoesVigiaClient op) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel nivel) => nivel >= op.NivelMinimoCaptura && nivel != LogLevel.None;

        public void Log<TState>(LogLevel nivel, EventId id, TState state, Exception? excecao,
            Func<TState, Exception?, string> formatar)
        {
            if (!IsEnabled(nivel)) return;
            if (categoria.StartsWith("Microsoft.") || categoria.StartsWith("System.")) return;

            var evento = new EventoEntrada
            {
                Nivel = MapearNivel(nivel),
                Mensagem = formatar(state, excecao),
                ExcecaoTipo = excecao?.GetType().FullName,
                StackTrace = excecao?.ToString(),
                DadosExtras = new() { ["categoria"] = categoria, ["eventId"] = id.Id.ToString() },
            };

            var cliente = sp.GetRequiredService<VigiaClient>();
            _ = cliente.Enviar(evento); // fire-and-forget; VigiaClient engole falhas
        }

        private static string MapearNivel(LogLevel nivel) => nivel switch
        {
            LogLevel.Error or LogLevel.Critical => "Erro",
            LogLevel.Warning => "Aviso",
            _ => "Info",
        };
    }
}
