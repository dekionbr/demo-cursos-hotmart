using Cursos.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Infra.Persistencia;

public static class DadosIniciais
{
    public static async Task AplicarAsync(CursosDbContext db, CancellationToken ct = default)
    {
        if (await db.Cursos.AnyAsync(ct)) return;

        var webhooks = new Curso("Webhooks sem medo", "Como receber eventos de terceiros sem perder (nem duplicar) nada.");
        webhooks.AdicionarAula("O que é um webhook", previaGratuita: true);
        webhooks.AdicionarAula("Entrega \"pelo menos uma vez\" e idempotência");
        webhooks.AdicionarAula("Filas: responder rápido, processar depois");

        var docker = new Curso(".NET 10 em contêiner", "Do Dockerfile multi-stage ao docker compose com PostgreSQL.");
        docker.AdicionarAula("Por que multi-stage", previaGratuita: true);
        docker.AdicionarAula("Compose, health checks e variáveis de ambiente");

        db.Cursos.AddRange(webhooks, docker);
        await db.SaveChangesAsync(ct);
    }
}
