using Cursos.Dominio;
using Cursos.Infra.Pagamentos;
using Cursos.Infra.Persistencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Web.Controllers;

[Authorize, Route("assinatura")]
public sealed class AssinaturaController(
    CursosDbContext db,
    IProvedorDePagamento pagamento,
    TimeProvider relogio) : Controller
{
    private static readonly TimeSpan PeriodoDoPlano = TimeSpan.FromDays(30);

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Provedor"] = pagamento.Nome;
        ViewData["Agora"] = relogio.GetUtcNow();
        return View(await AssinaturaAsync(ct));
    }

    [HttpPost("assinar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Assinar(CancellationToken ct)
    {
        var aluno = await db.Alunos.SingleAsync(a => a.Id == User.IdDoAluno(), ct);
        if (await AssinaturaAsync(ct) is null)
        {
            db.Assinaturas.Add(Assinatura.Iniciar(aluno.Id, relogio.GetUtcNow()));
            await db.SaveChangesAsync(ct);
        }

        return Redirect(pagamento.ObterUrlDeCheckout(aluno).ToString());
    }

    // ---- Checkout simulado (só existe na Parte 1) ----

    [HttpGet("simular")]
    public IActionResult Simular() => pagamento is CheckoutSimulado ? View() : NotFound();

    [HttpPost("simular"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarSimulacao(CancellationToken ct)
    {
        if (pagamento is not CheckoutSimulado) return NotFound();

        var assinatura = await AssinaturaAsync(ct);
        if (assinatura is null) return RedirectToAction(nameof(Index));

        var agora = relogio.GetUtcNow();
        assinatura.Ativar(agora + PeriodoDoPlano, agora);
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("cancelar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(CancellationToken ct)
    {
        var assinatura = await AssinaturaAsync(ct);
        if (assinatura is not null)
        {
            assinatura.Cancelar(relogio.GetUtcNow());
            await db.SaveChangesAsync(ct);
        }

        return RedirectToAction(nameof(Index));
    }

    private Task<Assinatura?> AssinaturaAsync(CancellationToken ct)
    {
        var alunoId = User.IdDoAluno();
        return db.Assinaturas.SingleOrDefaultAsync(a => a.AlunoId == alunoId, ct);
    }
}
