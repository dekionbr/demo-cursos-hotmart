using Cursos.Dominio;

namespace Cursos.Testes;

public sealed class CursoTests
{
    [Fact]
    public void Aulas_sao_numeradas_na_ordem_em_que_sao_adicionadas()
    {
        var curso = new Curso("Curso", "");
        curso.AdicionarAula("Primeira");
        curso.AdicionarAula("Segunda");

        Assert.Equal(["Primeira", "Segunda"], curso.Aulas.Select(a => a.Titulo));
        Assert.Equal([1, 2], curso.Aulas.Select(a => a.Ordem));
    }

    [Fact]
    public void Email_do_aluno_e_normalizado()
    {
        var aluno = new Aluno("Maria", "  Maria@Exemplo.COM ");

        Assert.Equal("maria@exemplo.com", aluno.Email);
    }
}
