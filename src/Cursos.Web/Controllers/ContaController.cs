using System.Security.Claims;
using Cursos.Dominio;
using Cursos.Infra.Persistencia;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Web.Controllers;

/// <summary>
/// Login de demonstração: só nome e e-mail, sem senha. Serve para ter um
/// "aluno logado" e nada mais; não use isso em produção.
/// </summary>
[Route("conta")]
public sealed class ContaController(CursosDbContext db) : Controller
{
    [HttpGet("entrar")]
    public IActionResult Entrar(string? returnUrl = null) => View(model: returnUrl);

    [HttpPost("entrar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrar(string nome, string email, string? returnUrl, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
        {
            ModelState.AddModelError(string.Empty, "Informe nome e e-mail.");
            return View(model: returnUrl);
        }

        var emailNormalizado = Aluno.NormalizarEmail(email);
        var aluno = await db.Alunos.SingleOrDefaultAsync(a => a.Email == emailNormalizado, ct);
        if (aluno is null)
        {
            aluno = new Aluno(nome, email);
            db.Alunos.Add(aluno);
            await db.SaveChangesAsync(ct);
        }

        var identidade = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, aluno.Id.ToString()),
                new Claim(ClaimTypes.Name, aluno.Nome),
                new Claim(ClaimTypes.Email, aluno.Email),
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identidade));
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
    }

    [HttpPost("sair"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync();
        return LocalRedirect("/");
    }
}
