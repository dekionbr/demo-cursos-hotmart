namespace Cursos.Dominio;

public sealed class TransicaoInvalidaException(StatusAssinatura de, string operacao)
    : InvalidOperationException($"Não é possível '{operacao}' uma assinatura com status {de}.")
{
    public StatusAssinatura De { get; } = de;
    public string Operacao { get; } = operacao;
}
