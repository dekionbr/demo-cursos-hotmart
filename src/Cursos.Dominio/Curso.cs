namespace Cursos.Dominio;

public sealed class Curso
{
    private readonly List<Aula> _aulas = [];

    private Curso() { } // EF Core

    public Curso(string titulo, string descricao)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Título é obrigatório.", nameof(titulo));

        Id = Guid.NewGuid();
        Titulo = titulo.Trim();
        Descricao = descricao.Trim();
    }

    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public IReadOnlyList<Aula> Aulas => _aulas.OrderBy(a => a.Ordem).ToList();

    public Aula AdicionarAula(string titulo, bool previaGratuita = false)
    {
        var aula = new Aula(Id, titulo, _aulas.Count + 1, previaGratuita);
        _aulas.Add(aula);
        return aula;
    }
}

public sealed class Aula
{
    private Aula() { } // EF Core

    internal Aula(Guid cursoId, string titulo, int ordem, bool previaGratuita)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Título é obrigatório.", nameof(titulo));

        Id = Guid.NewGuid();
        CursoId = cursoId;
        Titulo = titulo.Trim();
        Ordem = ordem;
        PreviaGratuita = previaGratuita;
    }

    public Guid Id { get; private set; }
    public Guid CursoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public int Ordem { get; private set; }

    /// <summary>Aula aberta a qualquer visitante, mesmo sem assinatura.</summary>
    public bool PreviaGratuita { get; private set; }
}
