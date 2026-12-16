using Cursos.Dominio;

namespace Cursos.Testes;

public sealed class RegraDeAcessoTests
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 6, 12, 0, 0, TimeSpan.Zero);

    private static (Aula previa, Aula paga) Aulas()
    {
        var curso = new Curso("Curso de teste", "");
        return (curso.AdicionarAula("Prévia", previaGratuita: true), curso.AdicionarAula("Paga"));
    }

    [Fact]
    public void Visitante_sem_assinatura_assiste_so_a_previa()
    {
        var (previa, paga) = Aulas();

        Assert.True(RegraDeAcesso.PodeAssistir(previa, null, Agora));
        Assert.False(RegraDeAcesso.PodeAssistir(paga, null, Agora));
    }

    [Fact]
    public void Assinante_ativo_assiste_aula_paga()
    {
        var (_, paga) = Aulas();
        var assinatura = Assinatura.Iniciar(Guid.NewGuid(), Agora);
        assinatura.Ativar(Agora.AddDays(30), Agora);

        Assert.True(RegraDeAcesso.PodeAssistir(paga, assinatura, Agora));
    }

    [Fact]
    public void Assinatura_pendente_nao_libera_aula_paga()
    {
        var (_, paga) = Aulas();
        var assinatura = Assinatura.Iniciar(Guid.NewGuid(), Agora);

        Assert.False(RegraDeAcesso.PodeAssistir(paga, assinatura, Agora));
    }
}
