namespace Cursos.Dominio;

/// <summary>
/// Assinatura da plataforma (um plano dá acesso a todos os cursos).
/// É uma pequena máquina de estados: na Parte 1 as transições são disparadas
/// pela própria aplicação; na Parte 2 elas passam a ser disparadas pelos
/// eventos de webhook da Hotmart.
/// </summary>
public sealed class Assinatura
{
    /// <summary>Tempo de tolerância depois do vencimento quando a renovação atrasa.</summary>
    public static readonly TimeSpan Carencia = TimeSpan.FromDays(3);

    private Assinatura() { } // EF Core

    private Assinatura(Guid alunoId, DateTimeOffset agora)
    {
        Id = Guid.NewGuid();
        AlunoId = alunoId;
        Status = StatusAssinatura.Pendente;
        CriadaEm = agora;
        AtualizadaEm = agora;
    }

    public Guid Id { get; private set; }
    public Guid AlunoId { get; private set; }
    public StatusAssinatura Status { get; private set; }
    public DateTimeOffset? ValidaAte { get; private set; }
    public DateTimeOffset CriadaEm { get; private set; }
    public DateTimeOffset AtualizadaEm { get; private set; }

    public static Assinatura Iniciar(Guid alunoId, DateTimeOffset agora)
    {
        if (alunoId == Guid.Empty) throw new ArgumentException("Aluno é obrigatório.", nameof(alunoId));
        return new Assinatura(alunoId, agora);
    }

    /// <summary>Pagamento confirmado (primeira compra ou renovação).</summary>
    public void Ativar(DateTimeOffset validaAte, DateTimeOffset agora)
    {
        GarantirQueNaoEstaRevogada(nameof(Ativar));
        if (validaAte <= agora) throw new ArgumentException("A validade precisa estar no futuro.", nameof(validaAte));

        // Um evento antigo não pode encurtar um período já pago.
        if (ValidaAte is { } atual && atual > validaAte) validaAte = atual;

        Status = StatusAssinatura.Ativa;
        ValidaAte = validaAte;
        AtualizadaEm = agora;
    }

    public void MarcarAtraso(DateTimeOffset agora)
    {
        if (Status != StatusAssinatura.Ativa) throw new TransicaoInvalidaException(Status, nameof(MarcarAtraso));
        Status = StatusAssinatura.Atrasada;
        AtualizadaEm = agora;
    }

    public void Cancelar(DateTimeOffset agora)
    {
        if (Status is StatusAssinatura.Revogada or StatusAssinatura.Cancelada)
            throw new TransicaoInvalidaException(Status, nameof(Cancelar));
        Status = StatusAssinatura.Cancelada;
        AtualizadaEm = agora;
    }

    /// <summary>Reembolso ou chargeback: o acesso cai na hora e não volta.</summary>
    public void Revogar(DateTimeOffset agora)
    {
        Status = StatusAssinatura.Revogada;
        ValidaAte = null;
        AtualizadaEm = agora;
    }

    public bool PermiteAcesso(DateTimeOffset agora) => Status switch
    {
        StatusAssinatura.Ativa => ValidaAte > agora,
        StatusAssinatura.Cancelada => ValidaAte > agora,
        StatusAssinatura.Atrasada => ValidaAte + Carencia > agora,
        _ => false,
    };

    private void GarantirQueNaoEstaRevogada(string operacao)
    {
        if (Status == StatusAssinatura.Revogada) throw new TransicaoInvalidaException(Status, operacao);
    }
}
