using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations.BarbeariaOperacionalDb
{
    /// <inheritdoc />
    public partial class CriarDesafioVerificacaoWhatsApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("0453e2a2-5e68-437c-aff6-ff72c0787993"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("44ce4fb4-f43e-4a5f-8acd-355f0ce1f50a"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("48234166-d766-47c8-96f5-e1c20ffa1f60"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("71b70065-14e5-4e15-8b67-954835bd4ff3"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("8eb0a42f-baaf-41b7-a666-29ffc619e832"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("9c48bd2f-8e90-41ee-a1b3-8cb8570d92e6"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("ccdead2d-ea13-4601-9c13-50a0b56bcec3"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("ec1da232-872a-4337-b405-06fe15c13ab5"));

            migrationBuilder.CreateTable(
                name: "DesafiosVerificacaoWhatsApp",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TelefoneE164 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CodigoHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CodigoProtegido = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Tentativas = table.Column<int>(type: "int", nullable: false),
                    ExpiraEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataConfirmacaoUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UltimoEnvioEmUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BloqueadoAteUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesafiosVerificacaoWhatsApp", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 478, DateTimeKind.Utc).AddTicks(2453));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 478, DateTimeKind.Utc).AddTicks(5476));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 478, DateTimeKind.Utc).AddTicks(5480));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 484, DateTimeKind.Utc).AddTicks(3367));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 484, DateTimeKind.Utc).AddTicks(4595));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 484, DateTimeKind.Utc).AddTicks(4611));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 484, DateTimeKind.Utc).AddTicks(4614));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 484, DateTimeKind.Utc).AddTicks(4636));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 484, DateTimeKind.Utc).AddTicks(4638));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 486, DateTimeKind.Utc).AddTicks(3826));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 486, DateTimeKind.Utc).AddTicks(5443));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 486, DateTimeKind.Utc).AddTicks(5448));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 474, DateTimeKind.Utc).AddTicks(5908));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7633));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7650));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7657));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7664));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7743));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000007"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7750));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000008"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7773));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000009"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7781));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000010"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7789));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000011"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 476, DateTimeKind.Utc).AddTicks(7796));

            migrationBuilder.InsertData(
                table: "ProfissionalServicos",
                columns: new[] { "Id", "Ativo", "DataAtualizacao", "DataCadastro", "DataVinculo", "DuracaoPersonalizada", "EmpresaId", "ProfissionalId", "ServicoId", "ValorPersonalizado" },
                values: new object[,]
                {
                    { new Guid("0936a798-1d22-4e9e-93c8-31e8054ab5f6"), 3, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9744), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9736), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("14b0da37-6331-444d-b289-8d5360381b92"), 3, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9733), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9732), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111114"), 90m },
                    { new Guid("5b0f0881-92a3-45ba-8ca2-1cc7f2d0d85b"), 3, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9757), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9756), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("6b5737c9-af87-4c14-b21a-1b18f83f5e6a"), 1, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9723), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9715), 35, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111112"), 70m },
                    { new Guid("6e4f2126-dffa-4c79-8faa-042d1ed48540"), 3, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9766), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9765), 10, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("786ff59c-4641-4612-a983-7271a79880a4"), 3, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9762), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9761), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111116"), 90m },
                    { new Guid("ded21357-08c7-4c9e-9016-b0da62e07846"), 3, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9728), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(9727), 40, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111113"), 80m },
                    { new Guid("e068c990-eff5-4460-afb7-43d12c5a36f9"), 1, null, new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(7288), new DateTime(2026, 12, 21, 23, 29, 14, 480, DateTimeKind.Utc).AddTicks(7259), 25, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), 50m }
                });

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(5768));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9220));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9227));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9231));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9235));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9250));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9254));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9258));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 21, 23, 29, 14, 479, DateTimeKind.Utc).AddTicks(9263));

            migrationBuilder.CreateIndex(
                name: "IX_DesafiosVerificacaoWhatsApp_EmpresaId_TelefoneE164",
                table: "DesafiosVerificacaoWhatsApp",
                columns: new[] { "EmpresaId", "TelefoneE164" },
                unique: true,
                filter: "[Status] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DesafiosVerificacaoWhatsApp_EmpresaId_TelefoneE164_Status",
                table: "DesafiosVerificacaoWhatsApp",
                columns: new[] { "EmpresaId", "TelefoneE164", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DesafiosVerificacaoWhatsApp_Status_ExpiraEmUtc",
                table: "DesafiosVerificacaoWhatsApp",
                columns: new[] { "Status", "ExpiraEmUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DesafiosVerificacaoWhatsApp");

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("0936a798-1d22-4e9e-93c8-31e8054ab5f6"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("14b0da37-6331-444d-b289-8d5360381b92"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("5b0f0881-92a3-45ba-8ca2-1cc7f2d0d85b"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("6b5737c9-af87-4c14-b21a-1b18f83f5e6a"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("6e4f2126-dffa-4c79-8faa-042d1ed48540"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("786ff59c-4641-4612-a983-7271a79880a4"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("ded21357-08c7-4c9e-9016-b0da62e07846"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("e068c990-eff5-4460-afb7-43d12c5a36f9"));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 358, DateTimeKind.Utc).AddTicks(3678));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 358, DateTimeKind.Utc).AddTicks(5421));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 358, DateTimeKind.Utc).AddTicks(5424));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 361, DateTimeKind.Utc).AddTicks(4290));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 361, DateTimeKind.Utc).AddTicks(5040));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 361, DateTimeKind.Utc).AddTicks(5042));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 361, DateTimeKind.Utc).AddTicks(5043));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 361, DateTimeKind.Utc).AddTicks(5044));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 361, DateTimeKind.Utc).AddTicks(5050));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 362, DateTimeKind.Utc).AddTicks(6444));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 362, DateTimeKind.Utc).AddTicks(7413));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 362, DateTimeKind.Utc).AddTicks(7416));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 356, DateTimeKind.Utc).AddTicks(8007));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4261));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4275));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4281));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4285));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000007"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4341));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000008"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4345));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000009"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4349));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000010"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4354));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000011"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 357, DateTimeKind.Utc).AddTicks(4361));

            migrationBuilder.InsertData(
                table: "ProfissionalServicos",
                columns: new[] { "Id", "Ativo", "DataAtualizacao", "DataCadastro", "DataVinculo", "DuracaoPersonalizada", "EmpresaId", "ProfissionalId", "ServicoId", "ValorPersonalizado" },
                values: new object[,]
                {
                    { new Guid("0453e2a2-5e68-437c-aff6-ff72c0787993"), 3, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9665), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9664), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111116"), 90m },
                    { new Guid("44ce4fb4-f43e-4a5f-8acd-355f0ce1f50a"), 3, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9667), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9667), 10, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("48234166-d766-47c8-96f5-e1c20ffa1f60"), 1, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(8238), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(8231), 25, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("71b70065-14e5-4e15-8b67-954835bd4ff3"), 1, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9637), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9633), 35, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111112"), 70m },
                    { new Guid("8eb0a42f-baaf-41b7-a666-29ffc619e832"), 3, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9649), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9648), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111114"), 90m },
                    { new Guid("9c48bd2f-8e90-41ee-a1b3-8cb8570d92e6"), 3, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9652), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9651), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("ccdead2d-ea13-4601-9c13-50a0b56bcec3"), 3, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9646), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9645), 40, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111113"), 80m },
                    { new Guid("ec1da232-872a-4337-b405-06fe15c13ab5"), 3, null, new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9659), new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(9658), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111115"), 90m }
                });

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(1496));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3460));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3464));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3467));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3478));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3486));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3488));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3491));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 28, 9, 359, DateTimeKind.Utc).AddTicks(3494));
        }
    }
}
