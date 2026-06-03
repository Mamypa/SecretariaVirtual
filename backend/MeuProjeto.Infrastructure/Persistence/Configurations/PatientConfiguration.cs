using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Pacientes");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Cpf)
            .HasMaxLength(14);

        builder.Property(x => x.DataNascimento)
            .HasColumnType("date");

        builder.Property(x => x.Telefone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.Observacoes)
            .HasColumnType("text");

        builder.Property(x => x.Ativo)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Cpf)
            .IsUnique();

        builder.HasMany(x => x.Agendamentos)
            .WithOne(x => x.Paciente)
            .HasForeignKey(x => x.PacienteId);
    }
}
