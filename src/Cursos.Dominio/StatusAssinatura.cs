namespace Cursos.Dominio;

public enum StatusAssinatura
{
    /// <summary>Checkout iniciado, pagamento ainda não confirmado.</summary>
    Pendente = 0,

    /// <summary>Pagamento confirmado; acesso liberado até <see cref="Assinatura.ValidaAte"/>.</summary>
    Ativa = 1,

    /// <summary>Renovação não paga; acesso mantido só durante a carência.</summary>
    Atrasada = 2,

    /// <summary>O aluno cancelou a renovação; acesso mantido até o fim do período pago.</summary>
    Cancelada = 3,

    /// <summary>Dinheiro devolvido (reembolso ou chargeback); acesso revogado na hora. Estado final.</summary>
    Revogada = 4,
}
