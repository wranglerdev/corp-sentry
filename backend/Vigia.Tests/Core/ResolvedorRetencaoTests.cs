using Vigia.Core.Regras;
using Xunit;

namespace Vigia.Tests.Core;

public class ResolvedorRetencaoTests
{
    [Fact]
    public void Usa_config_quando_env_ausente()
    {
        Assert.Equal(30, ResolvedorRetencao.Resolver(30, null));
        Assert.Equal(30, ResolvedorRetencao.Resolver(30, "   "));
    }

    [Fact]
    public void Env_sobrepoe_config()
    {
        Assert.Equal(7, ResolvedorRetencao.Resolver(30, "7"));
        Assert.Equal(-1, ResolvedorRetencao.Resolver(30, "-1"));
    }

    [Fact]
    public void Env_invalido_cai_no_config()
    {
        Assert.Equal(30, ResolvedorRetencao.Resolver(30, "abc"));
    }
}
