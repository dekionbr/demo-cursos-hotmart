namespace Cursos.Dominio;

/// <summary>
/// Porta para o meio de pagamento. Na Parte 1 existe só um checkout simulado;
/// na Parte 2 entra a implementação da Hotmart, sem mudar o domínio.
/// </summary>
public interface IProvedorDePagamento
{
    string Nome { get; }

    /// <summary>URL para onde o aluno é enviado para pagar a assinatura.</summary>
    Uri ObterUrlDeCheckout(Aluno aluno);
}
