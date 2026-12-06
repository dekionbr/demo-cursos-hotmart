namespace Cursos.Dominio;

public sealed class Aluno
{
    private Aluno() { } // EF Core

    public Aluno(string nome, string email)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("E-mail é obrigatório.", nameof(email));

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Email = NormalizarEmail(email);
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    /// <summary>
    /// E-mail normalizado. Na Parte 2 é por ele que o comprador da Hotmart
    /// será associado ao aluno da plataforma.
    /// </summary>
    public string Email { get; private set; } = string.Empty;

    public static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}
