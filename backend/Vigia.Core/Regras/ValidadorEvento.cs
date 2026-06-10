using Vigia.Core.Modelos;

namespace Vigia.Core.Regras;

/// <summary>Valida o payload de ingestão antes de virar um <see cref="Evento"/>.</summary>
public static class ValidadorEvento
{
    public static ResultadoValidacao Validar(EventoEntradaDto dto)
    {
        var resultado = new ResultadoValidacao();

        if (string.IsNullOrWhiteSpace(dto.Sistema))
            resultado.Adicionar("O campo 'sistema' é obrigatório.");
        if (string.IsNullOrWhiteSpace(dto.Host))
            resultado.Adicionar("O campo 'host' é obrigatório.");
        if (string.IsNullOrWhiteSpace(dto.Mensagem))
            resultado.Adicionar("O campo 'mensagem' é obrigatório.");

        // Nível é opcional (default Erro); se vier preenchido, precisa ser válido.
        if (!string.IsNullOrWhiteSpace(dto.Nivel) && !Niveis.EhValido(dto.Nivel))
            resultado.Adicionar($"Nível inválido: '{dto.Nivel}'. Use Erro, Aviso ou Info.");

        return resultado;
    }
}
