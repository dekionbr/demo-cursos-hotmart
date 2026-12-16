using Cursos.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Cursos.Infra.Persistencia;

public sealed class CursosDbContext(DbContextOptions<CursosDbContext> options) : DbContext(options)
{
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Aula> Aulas => Set<Aula>();
    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>(e =>
        {
            e.ToTable("alunos");
            e.HasKey(a => a.Id);
            e.Property(a => a.Nome).HasMaxLength(200).IsRequired();
            e.Property(a => a.Email).HasMaxLength(320).IsRequired();
            e.HasIndex(a => a.Email).IsUnique();
        });

        modelBuilder.Entity<Curso>(e =>
        {
            e.ToTable("cursos");
            e.HasKey(c => c.Id);
            e.Property(c => c.Titulo).HasMaxLength(200).IsRequired();
            e.Property(c => c.Descricao).HasMaxLength(2000);
            e.HasMany(c => c.Aulas).WithOne().HasForeignKey(a => a.CursoId);
            e.Navigation(c => c.Aulas).HasField("_aulas").UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Aula>(e =>
        {
            e.ToTable("aulas");
            e.HasKey(a => a.Id);
            e.Property(a => a.Titulo).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Assinatura>(e =>
        {
            e.ToTable("assinaturas");
            e.HasKey(a => a.Id);
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne<Aluno>().WithMany().HasForeignKey(a => a.AlunoId);
            // Uma assinatura por aluno nesta demo.
            e.HasIndex(a => a.AlunoId).IsUnique();
        });
    }
}
