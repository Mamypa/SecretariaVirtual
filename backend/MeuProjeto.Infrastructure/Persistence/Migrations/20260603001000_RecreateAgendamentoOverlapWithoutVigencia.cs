using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeuProjeto.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RecreateAgendamentoOverlapWithoutVigencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Agendamentos"
                DROP CONSTRAINT IF EXISTS "EX_Agendamentos_SemSobreposicao";
                """);

            migrationBuilder.Sql("""CREATE EXTENSION IF NOT EXISTS btree_gist;""");

            migrationBuilder.Sql("""
                ALTER TABLE "Agendamentos"
                ADD CONSTRAINT "EX_Agendamentos_SemSobreposicao"
                EXCLUDE USING gist
                (
                    "DiaSemana" WITH =,
                    int4range(
                        (EXTRACT(HOUR FROM "HoraInicio")::int * 60) + EXTRACT(MINUTE FROM "HoraInicio")::int,
                        (EXTRACT(HOUR FROM "HoraFim")::int * 60) + EXTRACT(MINUTE FROM "HoraFim")::int,
                        '[)'
                    ) WITH &&
                )
                WHERE ("Ativo" = true);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Agendamentos"
                DROP CONSTRAINT IF EXISTS "EX_Agendamentos_SemSobreposicao";
                """);
        }
    }
}
