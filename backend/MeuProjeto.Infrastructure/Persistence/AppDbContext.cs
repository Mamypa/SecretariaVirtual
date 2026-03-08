using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Domain.Enums;
using MeuProjeto.Infrastructure.Identity;

namespace MeuProjeto.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<RecurringAppointment> RecurringAppointments => Set<RecurringAppointment>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<TimeOff> TimeOffs => Set<TimeOff>();
    public DbSet<Notification> Notifications => Set<Notification>();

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

        // Patients seed
        var patientIds = new[]
        {
            Guid.Parse("aaaa0000-0000-0000-0000-000000000001"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000002"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000003"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000004"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000005"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000006"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000007"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000008"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000009"),
            Guid.Parse("aaaa0000-0000-0000-0000-000000000010")
        };

        builder.Entity<Patient>().HasData(
            new Patient { Id = patientIds[0], FullName = "Victor Almeida", Phone = "+5511999990001", Email = "victor.almeida@email.com", Notes = "Retorno trimestral." },
            new Patient { Id = patientIds[1], FullName = "Mariana Souza", Phone = "+5511999990002", Email = "mariana.souza@email.com", Notes = "Prefere manhã." },
            new Patient { Id = patientIds[2], FullName = "Gabriel Lima", Phone = "+5511999990003", Email = "gabriel.lima@email.com" },
            new Patient { Id = patientIds[3], FullName = "Ana Beatriz Costa", Phone = "+5511999990004", Email = "ana.costa@email.com" },
            new Patient { Id = patientIds[4], FullName = "Felipe Rocha", Phone = "+5511999990005", Email = "felipe.rocha@email.com" },
            new Patient { Id = patientIds[5], FullName = "Juliana Ferreira", Phone = "+5511999990006", Email = "juliana.ferreira@email.com" },
            new Patient { Id = patientIds[6], FullName = "Rafael Gomes", Phone = "+5511999990007", Email = "rafael.gomes@email.com" },
            new Patient { Id = patientIds[7], FullName = "Isabela Martins", Phone = "+5511999990008", Email = "isabela.martins@email.com" },
            new Patient { Id = patientIds[8], FullName = "Pedro Henrique", Phone = "+5511999990009", Email = "pedro.henrique@email.com" },
            new Patient { Id = patientIds[9], FullName = "Camila Nunes", Phone = "+5511999990010", Email = "camila.nunes@email.com" }
        );

        // Recurring appointments seed
        var recurringId1 = Guid.Parse("bbbb0000-0000-0000-0000-000000000001");
        var recurringId2 = Guid.Parse("bbbb0000-0000-0000-0000-000000000002");

        builder.Entity<RecurringAppointment>().HasData(
            new RecurringAppointment
            {
                Id = recurringId1,
                PatientId = patientIds[0],
                DayOfWeek = DayOfWeek.Tuesday,
                StartTime = new TimeOnly(14, 0),
                DurationMinutes = 30,
                IsActive = true,
                Notes = "Fisioterapia semanal."
            },
            new RecurringAppointment
            {
                Id = recurringId2,
                PatientId = patientIds[1],
                DayOfWeek = DayOfWeek.Thursday,
                StartTime = new TimeOnly(9, 30),
                DurationMinutes = 45,
                IsActive = true,
                Notes = "Psicoterapia."
            }
        );

        // Appointments seed (manual occurrences + 1 from recurring)
        builder.Entity<Appointment>().HasData(
            new Appointment
            {
                Id = Guid.Parse("cccc0000-0000-0000-0000-000000000001"),
                PatientId = patientIds[0],
                RecurringAppointmentId = recurringId1,
                OccurrenceDate = new DateOnly(2025, 1, 28),
                StartsAtUtc = new DateTime(2025, 1, 28, 14, 0, 0, DateTimeKind.Utc),
                EndsAtUtc = new DateTime(2025, 1, 28, 14, 30, 0, DateTimeKind.Utc),
                Status = AppointmentStatus.Confirmed,
                IsException = false,
                Notes = "Confirmado pelo WhatsApp."
            },
            new Appointment
            {
                Id = Guid.Parse("cccc0000-0000-0000-0000-000000000002"),
                PatientId = patientIds[2],
                RecurringAppointmentId = null,
                OccurrenceDate = new DateOnly(2025, 1, 27),
                StartsAtUtc = new DateTime(2025, 1, 27, 10, 0, 0, DateTimeKind.Utc),
                EndsAtUtc = new DateTime(2025, 1, 27, 10, 30, 0, DateTimeKind.Utc),
                Status = AppointmentStatus.Scheduled,
                IsException = false,
                Notes = "Primeira consulta."
            },
            new Appointment
            {
                Id = Guid.Parse("cccc0000-0000-0000-0000-000000000003"),
                PatientId = patientIds[3],
                RecurringAppointmentId = null,
                OccurrenceDate = new DateOnly(2025, 1, 29),
                StartsAtUtc = new DateTime(2025, 1, 29, 16, 0, 0, DateTimeKind.Utc),
                EndsAtUtc = new DateTime(2025, 1, 29, 16, 30, 0, DateTimeKind.Utc),
                Status = AppointmentStatus.Scheduled,
                IsException = false,
                Notes = "Consulta de retorno."
            }
        );
    }
}
