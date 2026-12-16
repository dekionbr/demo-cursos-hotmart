namespace Cursos.Web.Models;

public sealed record DetalhesDoCurso(Guid Id, string Titulo, string Descricao, IReadOnlyList<AulaNaLista> Aulas);

public sealed record AulaNaLista(Guid Id, int Ordem, string Titulo, bool PreviaGratuita, bool Liberada);
