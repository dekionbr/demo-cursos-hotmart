using System.Diagnostics;
using Cursos.Infra.Persistencia;
using Cursos.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Web.Controllers;

public sealed class HomeController(CursosDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var cursos = await db.Cursos.AsNoTracking().OrderBy(c => c.Titulo).ToListAsync(ct);
        return View(cursos);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
