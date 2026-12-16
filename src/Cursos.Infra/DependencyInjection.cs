using Cursos.Dominio;
using Cursos.Infra.Pagamentos;
using Cursos.Infra.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cursos.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddInfra(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Cursos")
            ?? throw new InvalidOperationException("ConnectionStrings:Cursos não configurada.");

        services.AddDbContext<CursosDbContext>(o => o.UseNpgsql(connectionString));
        services.AddSingleton<IProvedorDePagamento, CheckoutSimulado>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }
}
