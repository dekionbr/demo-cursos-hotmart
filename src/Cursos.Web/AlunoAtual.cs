using System.Security.Claims;

namespace Cursos.Web;

public static class AlunoAtual
{
    public static Guid? IdDoAluno(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
