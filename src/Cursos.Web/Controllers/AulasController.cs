using Cursos.Dominio;
using Cursos.Infra.Persistencia;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Web.Controllers;

[Route("aulas")]
public sealed class AulasController(CursosDbContext db, TimeProvider relogio) : Controller
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Assistir(Guid id, CancellationToken ct)
    {
        var aula = await db.Aulas.AsNoTracking().SingleOrDefaultAsync(a => a.Id == id, ct);
        if (aula is null) return NotFound();

        Assinatura? assinatura = null;
        if (User.IdDoAluno() is { } alunoId)
            assinatura = await db.Assinaturas.AsNoTracking().SingleOrDefaultAsync(a => a.AlunoId == alunoId, ct);

        if (!RegraDeAcesso.PodeAssistir(aula, assinatura, relogio.GetUtcNow()))
        {
            return User.Identity?.IsAuthenticated == true
                ? RedirectToAction("Index", "Assinatura")
                : Challenge();
        }

        return View(aula);
    }
}
