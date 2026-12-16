namespace Cursos.Dominio;

public static class RegraDeAcesso
{
    /// <summary>A regra central da demo: só assiste quem tem assinatura válida (ou a aula é prévia).</summary>
    public static bool PodeAssistir(Aula aula, Assinatura? assinatura, DateTimeOffset agora)
    {
        ArgumentNullException.ThrowIfNull(aula);
        return aula.PreviaGratuita || assinatura?.PermiteAcesso(agora) == true;
    }
}
