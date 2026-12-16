using Cursos.Dominio;

namespace Cursos.Testes;

public sealed class AssinaturaTests
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 6, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid AlunoId = Guid.NewGuid();

    private static Assinatura AtivaPor(TimeSpan periodo)
    {
        var assinatura = Assinatura.Iniciar(AlunoId, Agora);
        assinatura.Ativar(Agora + periodo, Agora);
        return assinatura;
    }

    [Fact]
    public void Assinatura_recem_iniciada_fica_pendente_e_nao_libera_acesso()
    {
        var assinatura = Assinatura.Iniciar(AlunoId, Agora);

        Assert.Equal(StatusAssinatura.Pendente, assinatura.Status);
        Assert.False(assinatura.PermiteAcesso(Agora));
    }

    [Fact]
    public void Assinatura_ativa_libera_acesso_ate_o_vencimento()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(30));

        Assert.True(assinatura.PermiteAcesso(Agora.AddDays(29)));
        Assert.False(assinatura.PermiteAcesso(Agora.AddDays(30)));
    }

    [Fact]
    public void Ativacao_antiga_nao_encurta_um_periodo_ja_pago()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(60));

        // Um evento atrasado de uma compra anterior chega depois.
        assinatura.Ativar(Agora.AddDays(30), Agora);

        Assert.Equal(Agora.AddDays(60), assinatura.ValidaAte);
    }

    [Fact]
    public void Assinatura_atrasada_mantem_acesso_so_durante_a_carencia()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(30));
        var vencimento = assinatura.ValidaAte!.Value;

        assinatura.MarcarAtraso(vencimento);

        Assert.Equal(StatusAssinatura.Atrasada, assinatura.Status);
        Assert.True(assinatura.PermiteAcesso(vencimento + Assinatura.Carencia - TimeSpan.FromMinutes(1)));
        Assert.False(assinatura.PermiteAcesso(vencimento + Assinatura.Carencia));
    }

    [Fact]
    public void Pagamento_da_renovacao_tira_a_assinatura_do_atraso()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(30));
        var vencimento = assinatura.ValidaAte!.Value;
        assinatura.MarcarAtraso(vencimento);

        assinatura.Ativar(vencimento.AddDays(30), vencimento.AddDays(1));

        Assert.Equal(StatusAssinatura.Ativa, assinatura.Status);
        Assert.True(assinatura.PermiteAcesso(vencimento.AddDays(20)));
    }

    [Fact]
    public void Cancelamento_mantem_acesso_ate_o_fim_do_periodo_pago()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(30));

        assinatura.Cancelar(Agora.AddDays(10));

        Assert.Equal(StatusAssinatura.Cancelada, assinatura.Status);
        Assert.True(assinatura.PermiteAcesso(Agora.AddDays(29)));
        Assert.False(assinatura.PermiteAcesso(Agora.AddDays(30)));
    }

    [Fact]
    public void Revogacao_corta_o_acesso_na_hora()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(30));

        assinatura.Revogar(Agora.AddDays(1));

        Assert.Equal(StatusAssinatura.Revogada, assinatura.Status);
        Assert.Null(assinatura.ValidaAte);
        Assert.False(assinatura.PermiteAcesso(Agora.AddDays(1)));
    }

    [Fact]
    public void Assinatura_revogada_nao_pode_ser_reativada()
    {
        var assinatura = AtivaPor(TimeSpan.FromDays(30));
        assinatura.Revogar(Agora);

        var erro = Assert.Throws<TransicaoInvalidaException>(() => assinatura.Ativar(Agora.AddDays(30), Agora));
        Assert.Equal(StatusAssinatura.Revogada, erro.De);
    }

    [Theory]
    [InlineData(StatusAssinatura.Pendente)]
    [InlineData(StatusAssinatura.Cancelada)]
    public void So_assinatura_ativa_pode_entrar_em_atraso(StatusAssinatura status)
    {
        var assinatura = Assinatura.Iniciar(AlunoId, Agora);
        if (status == StatusAssinatura.Cancelada) assinatura.Cancelar(Agora);

        Assert.Throws<TransicaoInvalidaException>(() => assinatura.MarcarAtraso(Agora));
    }

    [Fact]
    public void Ativar_com_validade_no_passado_e_rejeitado()
    {
        var assinatura = Assinatura.Iniciar(AlunoId, Agora);

        Assert.Throws<ArgumentException>(() => assinatura.Ativar(Agora.AddDays(-1), Agora));
    }
}
