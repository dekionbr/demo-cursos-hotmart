using Cursos.Dominio;

namespace Cursos.Infra.Pagamentos;

/// <summary>
/// Provedor de mentira para a Parte 1: manda o aluno para uma página local
/// que confirma o "pagamento". Na Parte 2 ele dá lugar ao checkout da Hotmart.
/// </summary>
public sealed class CheckoutSimulado : IProvedorDePagamento
{
    public const string Rota = "/assinatura/simular";

    public string Nome => "Checkout simulado";

    public Uri ObterUrlDeCheckout(Aluno aluno) => new(Rota, UriKind.Relative);
}
