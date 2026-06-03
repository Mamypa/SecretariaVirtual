using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Infrastructure.Identity;

namespace MeuProjeto.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Patient> Pacientes => Set<Patient>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<TimeOff> TimeOffs => Set<TimeOff>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedInitialData(builder);
    }

    private static void SeedInitialData(ModelBuilder builder)
    {
        // Identity seed (admin user + roles) for initial access
        var adminRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var userRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var adminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        builder.Entity<IdentityRole<Guid>>().HasData(
            new IdentityRole<Guid>
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN"
            },
            new IdentityRole<Guid>
            {
                Id = userRoleId,
                Name = "User",
                NormalizedName = "USER"
            });

        var adminUser = new AppUser
        {
            Id = adminUserId,
            UserName = "admin@admin.com",
            NormalizedUserName = "ADMIN@ADMIN.COM",
            Email = "admin@admin.com",
            NormalizedEmail = "ADMIN@ADMIN.COM",
            EmailConfirmed = true,
            FullName = "Admin"
        };

        var hasher = new PasswordHasher<AppUser>();
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123");

        builder.Entity<AppUser>().HasData(adminUser);

        builder.Entity<IdentityUserRole<Guid>>().HasData(new IdentityUserRole<Guid>
        {
            UserId = adminUserId,
            RoleId = adminRoleId
        });

        // Pacientes seed
        var pacienteIds = new[]
        {
            Guid.Parse("aaaa0000-0000-0000-0000-000000000001"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000002"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000003"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000004"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000005")
        };

        builder.Entity<Patient>().HasData(
            new Patient { Id = pacienteIds[0], Nome = "Victor Almeida", Telefone = "+5511999990001", Email = "victor.almeida@email.com", Observacoes = "Retorno trimestral.", Ativo = true },
            new Patient { Id = pacienteIds[1], Nome = "Mariana Souza", Telefone = "+5511999990002", Email = "mariana.souza@email.com", Observacoes = "Prefere manhã.", Ativo = true },
            new Patient { Id = pacienteIds[2], Nome = "Gabriel Lima", Telefone = "+5511999990003", Email = "gabriel.lima@email.com", Ativo = true },
            new Patient { Id = pacienteIds[3], Nome = "Ana Beatriz Costa", Telefone = "+5511999990004", Email = "ana.costa@email.com", Ativo = true },
            new Patient { Id = pacienteIds[4], Nome = "Felipe Rocha", Telefone = "+5511999990005", Email = "felipe.rocha@email.com", Ativo = true }
        );

        // Agendamentos seed
        builder.Entity<Agendamento>().HasData(
            new Agendamento
            {
                Id = Guid.Parse("bbbb0000-0000-0000-0000-000000000001"),
                PacienteId = pacienteIds[0],
                DiaSemana = 2,
                HoraInicio = new TimeOnly(14, 0),
                HoraFim = new TimeOnly(14, 30),
                DataInicio = new DateOnly(2025, 1, 1),
                Ativo = true,
                Observacoes = "Fisioterapia semanal."
            },
            new Agendamento
            {
                Id = Guid.Parse("bbbb0000-0000-0000-0000-000000000002"),
                PacienteId = pacienteIds[1],
                DiaSemana = 4,
                HoraInicio = new TimeOnly(9, 30),
                HoraFim = new TimeOnly(10, 15),
                DataInicio = new DateOnly(2025, 1, 1),
                Ativo = true,
                Observacoes = "Psicoterapia."
            }
        );
    }
}
