using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Vigia.Client;

public static class VigiaClientExtensoes
{
    /// <summary>Registra o <see cref="VigiaClient"/> (HttpClient tipado) e suas opções.</summary>
    public static IServiceCollection AddVigia(this IServiceCollection servicos, Action<OpcoesVigiaClient> configurar)
    {
        servicos.Configure(configurar);
        servicos.AddHttpClient<VigiaClient>();
        return servicos;
    }

    /// <summary>Faz o ILogger padrão enviar logs (>= nível configurado) para o Vigia.</summary>
    public static ILoggingBuilder AddVigia(this ILoggingBuilder logging)
    {
        logging.Services.AddSingleton<ILoggerProvider, ProvedorLogVigia>();
        return logging;
    }
}
