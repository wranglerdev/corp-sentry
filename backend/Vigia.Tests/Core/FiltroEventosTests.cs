using Vigia.Core.Modelos;
using Xunit;

namespace Vigia.Tests.Core;

public class FiltroEventosTests
{
    [Fact]
    public void Normaliza_pagina_minima()
    {
        var filtro = new FiltroEventos { Pagina = 0 }.Normalizar();
        Assert.Equal(1, filtro.Pagina);
    }

    [Fact]
    public void Normaliza_tamanho_invalido_para_padrao()
    {
        var filtro = new FiltroEventos { TamanhoPagina = 0 }.Normalizar();
        Assert.Equal(FiltroEventos.TamanhoPaginaPadrao, filtro.TamanhoPagina);
    }

    [Fact]
    public void Limita_tamanho_maximo()
    {
        var filtro = new FiltroEventos { TamanhoPagina = 9999 }.Normalizar();
        Assert.Equal(FiltroEventos.TamanhoPaginaMaximo, filtro.TamanhoPagina);
    }

    [Fact]
    public void Calcula_deslocamento()
    {
        var filtro = new FiltroEventos { Pagina = 3, TamanhoPagina = 50 }.Normalizar();
        Assert.Equal(100, filtro.Deslocamento);
    }
}
