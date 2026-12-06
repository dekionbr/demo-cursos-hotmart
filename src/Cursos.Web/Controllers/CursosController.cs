using Cursos.Dominio;
using Cursos.Infra.Persistencia;
using Cursos.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Web.Controllers;

[Route("cursos")]
public sealed class CursosController(CursosDbContext db, TimeProvider relogio) : Controller
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Detalhes(Guid id, CancellationToken ct)
    {
        var curso = await db.Cursos.AsNoTracking().Include(c => c.Aulas).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (curso is null) return NotFound();

        var assinatura = await AssinaturaDoAlunoAsync(ct);
        var agora = relogio.GetUtcNow();
        var aulas = curso.Aulas
            .Select(a => new AulaNaLista(a.Id, a.Ordem, a.Titulo, a.PreviaGratuita, RegraDeAcesso.PodeAssistir(a, assinatura, agora)))
            .ToList();

        return View(new DetalhesDoCurso(curso.Id, curso.Titulo, curso.Descricao, aulas));
    }

    private async Task<Assinatura?> AssinaturaDoAlunoAsync(CancellationToken ct) =>
        User.IdDoAluno() is { } alunoId
            ? await db.Assinaturas.AsNoTracking().SingleOrDefaultAsync(a => a.AlunoId == alunoId, ct)
            : null;
}
