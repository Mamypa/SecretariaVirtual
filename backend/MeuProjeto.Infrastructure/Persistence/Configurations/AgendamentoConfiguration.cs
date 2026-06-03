using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Persistence.Configurations;

public class AgendamentoConfiguration : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> builder)
    {
        builder.ToTable("Agendamentos", table =>
        {
            table.HasCheckConstraint("CK_Agendamentos_DiaSemana", "\"DiaSemana\" BETWEEN 1 AND 7");
            table.HasCheckConstraint("CK_Agendamentos_HoraFimDepoisHoraInicio", "\"HoraFim\" > \"HoraInicio\"");
        });
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DiaSemana)
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(x => x.HoraInicio)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.HoraFim)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.DataInicio)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.DataFim)
            .HasColumnType("date");

        builder.Property(x => x.Ativo)
            .HasDefaultValue(true);

        builder.Property(x => x.Observacoes)
            .HasMaxLength(1000);

        builder.HasIndex(x => new { x.PacienteId, x.DiaSemana, x.HoraInicio });
    }
}
