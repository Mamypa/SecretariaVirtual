using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MeuProjeto.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialMedicalScheduler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeOffs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StartsAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    EndsAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    IsAllDay = table.Column<bool>(type: "boolean", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeOffs", x => x.Id);
                    table.CheckConstraint("CK_TimeOffs_EndsAfterStart", "\"EndsAtUtc\" > \"StartsAtUtc\"");
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecurringAppointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringAppointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecurringAppointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecurringAppointmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    OccurrenceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartsAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    EndsAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsException = table.Column<bool>(type: "boolean", nullable: false),
                    CancellationReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.CheckConstraint("CK_Appointments_EndsAfterStart", "\"EndsAtUtc\" > \"StartsAtUtc\"");
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Appointments_RecurringAppointments_RecurringAppointmentId",
                        column: x => x.RecurringAppointmentId,
                        principalTable: "RecurringAppointments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Channel = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ScheduledAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    SentAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: true),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    ProviderMessageId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LastError = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    PayloadJson = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222222"), null, "Admin", "ADMIN" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), 0, "33279ceb-6efc-4848-84e5-3c8ee4b8d1b6", "admin@admin.com", true, "Admin", false, null, "ADMIN@ADMIN.COM", "ADMIN@ADMIN.COM", "AQAAAAIAAYagAAAAEKwVLBMa6vUiJ1LTRrhE0Y9goZHx8+mvcehCpIjQ2uHpIvFisZzgPEHfcGxPJRgAdw==", null, false, null, false, "admin@admin.com" });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "CreatedAtUtc", "Email", "FullName", "Notes", "Phone", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { new Guid("aaaa0000-0000-0000-0000-000000000001"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4548), "victor.almeida@email.com", "Victor Almeida", "Retorno trimestral.", "+5511999990001", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000002"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4573), "mariana.souza@email.com", "Mariana Souza", "Prefere manhã.", "+5511999990002", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000003"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4591), "gabriel.lima@email.com", "Gabriel Lima", null, "+5511999990003", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000004"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4606), "ana.costa@email.com", "Ana Beatriz Costa", null, "+5511999990004", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000005"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4622), "felipe.rocha@email.com", "Felipe Rocha", null, "+5511999990005", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000006"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4637), "juliana.ferreira@email.com", "Juliana Ferreira", null, "+5511999990006", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000007"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4653), "rafael.gomes@email.com", "Rafael Gomes", null, "+5511999990007", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000008"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4675), "isabela.martins@email.com", "Isabela Martins", null, "+5511999990008", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000009"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4690), "pedro.henrique@email.com", "Pedro Henrique", null, "+5511999990009", null },
                    { new Guid("aaaa0000-0000-0000-0000-000000000010"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4706), "camila.nunes@email.com", "Camila Nunes", null, "+5511999990010", null }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "CancellationReason", "CreatedAtUtc", "EndsAtUtc", "IsException", "Notes", "OccurrenceDate", "PatientId", "RecurringAppointmentId", "StartsAtUtc", "Status", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { new Guid("cccc0000-0000-0000-0000-000000000002"), null, new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(5065), new DateTime(2025, 1, 27, 10, 30, 0, 0, DateTimeKind.Utc), false, "Primeira consulta.", new DateOnly(2025, 1, 27), new Guid("aaaa0000-0000-0000-0000-000000000003"), null, new DateTime(2025, 1, 27, 10, 0, 0, 0, DateTimeKind.Utc), 1, null },
                    { new Guid("cccc0000-0000-0000-0000-000000000003"), null, new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(5084), new DateTime(2025, 1, 29, 16, 30, 0, 0, DateTimeKind.Utc), false, "Consulta de retorno.", new DateOnly(2025, 1, 29), new Guid("aaaa0000-0000-0000-0000-000000000004"), null, new DateTime(2025, 1, 29, 16, 0, 0, 0, DateTimeKind.Utc), 1, null }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111111") });

            migrationBuilder.InsertData(
                table: "RecurringAppointments",
                columns: new[] { "Id", "CreatedAtUtc", "DayOfWeek", "DurationMinutes", "IsActive", "Notes", "PatientId", "StartTime", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { new Guid("bbbb0000-0000-0000-0000-000000000001"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4889), 2, 30, true, "Fisioterapia semanal.", new Guid("aaaa0000-0000-0000-0000-000000000001"), new TimeOnly(14, 0, 0), null },
                    { new Guid("bbbb0000-0000-0000-0000-000000000002"), new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(4913), 4, 45, true, "Psicoterapia.", new Guid("aaaa0000-0000-0000-0000-000000000002"), new TimeOnly(9, 30, 0), null }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "CancellationReason", "CreatedAtUtc", "EndsAtUtc", "IsException", "Notes", "OccurrenceDate", "PatientId", "RecurringAppointmentId", "StartsAtUtc", "Status", "UpdatedAtUtc" },
                values: new object[] { new Guid("cccc0000-0000-0000-0000-000000000001"), null, new DateTime(2026, 1, 27, 13, 30, 22, 636, DateTimeKind.Utc).AddTicks(5007), new DateTime(2025, 1, 28, 14, 30, 0, 0, DateTimeKind.Utc), false, "Confirmado pelo WhatsApp.", new DateOnly(2025, 1, 28), new Guid("aaaa0000-0000-0000-0000-000000000001"), new Guid("bbbb0000-0000-0000-0000-000000000001"), new DateTime(2025, 1, 28, 14, 0, 0, 0, DateTimeKind.Utc), 2, null });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_RecurringAppointmentId_OccurrenceDate",
                table: "Appointments",
                columns: new[] { "RecurringAppointmentId", "OccurrenceDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_StartsAtUtc",
                table: "Appointments",
                column: "StartsAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Status_StartsAtUtc",
                table: "Appointments",
                columns: new[] { "Status", "StartsAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_AppointmentId",
                table: "Notifications",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_Status_ScheduledAtUtc",
                table: "Notifications",
                columns: new[] { "Status", "ScheduledAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Phone",
                table: "Patients",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecurringAppointments_PatientId_DayOfWeek_StartTime",
                table: "RecurringAppointments",
                columns: new[] { "PatientId", "DayOfWeek", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_TimeOffs_StartsAtUtc",
                table: "TimeOffs",
                column: "StartsAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "TimeOffs");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "RecurringAppointments");

            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}
