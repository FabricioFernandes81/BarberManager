using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.BarbeariaSaasDb
{
    /// <inheritdoc />
    public partial class CriarVerificacaoClienteInstitucional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DesafiosVerificacaoCliente",
                schema: "Saas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TelefoneE164 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CodigoHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CodigoProtegido = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Tentativas = table.Column<int>(type: "int", nullable: false),
                    ExpiraEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataConfirmacaoUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UltimoEnvioEmUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BloqueadoAteUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Finalidade = table.Column<int>(type: "int", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesafiosVerificacaoCliente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnviosOtpInstitucionais",
                schema: "Saas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboxEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesafioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    InicioProcessamentoUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeaseExpiraEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinalizadoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProviderMessageId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Erro = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnviosOtpInstitucionais", x => x.Id);
                });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 922, DateTimeKind.Utc).AddTicks(3042));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 922, DateTimeKind.Utc).AddTicks(5297));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 922, DateTimeKind.Utc).AddTicks(5303));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 922, DateTimeKind.Utc).AddTicks(5312));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 922, DateTimeKind.Utc).AddTicks(5315));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 922, DateTimeKind.Utc).AddTicks(5376));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 919, DateTimeKind.Utc).AddTicks(3037));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 919, DateTimeKind.Utc).AddTicks(6916));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 919, DateTimeKind.Utc).AddTicks(6928));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 919, DateTimeKind.Utc).AddTicks(6932));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 919, DateTimeKind.Utc).AddTicks(6938));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 919, DateTimeKind.Utc).AddTicks(6961));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 923, DateTimeKind.Utc).AddTicks(535));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 923, DateTimeKind.Utc).AddTicks(1777));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 923, DateTimeKind.Utc).AddTicks(1782));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 923, DateTimeKind.Utc).AddTicks(1785));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 923, DateTimeKind.Utc).AddTicks(1788));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 923, DateTimeKind.Utc).AddTicks(1796));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 921, DateTimeKind.Utc).AddTicks(5170));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 921, DateTimeKind.Utc).AddTicks(7140));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 921, DateTimeKind.Utc).AddTicks(7254));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 921, DateTimeKind.Utc).AddTicks(7256));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 921, DateTimeKind.Utc).AddTicks(7259));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 921, DateTimeKind.Utc).AddTicks(7264));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 920, DateTimeKind.Utc).AddTicks(7816));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 920, DateTimeKind.Utc).AddTicks(9515));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 920, DateTimeKind.Utc).AddTicks(9518));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 920, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 920, DateTimeKind.Utc).AddTicks(9521));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 4, 47, 920, DateTimeKind.Utc).AddTicks(9523));

            migrationBuilder.CreateIndex(
                name: "IX_DesafiosVerificacaoCliente_Expiracao",
                schema: "Saas",
                table: "DesafiosVerificacaoCliente",
                columns: new[] { "Status", "ExpiraEmUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_DesafiosVerificacaoCliente_Telefone",
                schema: "Saas",
                table: "DesafiosVerificacaoCliente",
                columns: new[] { "TelefoneE164", "Finalidade", "Status" });

            migrationBuilder.CreateIndex(
                name: "UX_DesafiosVerificacaoCliente_Pendente",
                schema: "Saas",
                table: "DesafiosVerificacaoCliente",
                columns: new[] { "TelefoneE164", "Finalidade" },
                unique: true,
                filter: "[Status] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_EnviosOtpInstitucionais_Status_Lease",
                schema: "Saas",
                table: "EnviosOtpInstitucionais",
                columns: new[] { "Status", "LeaseExpiraEmUtc" });

            migrationBuilder.CreateIndex(
                name: "UX_EnviosOtpInstitucionais_OutboxEventId",
                schema: "Saas",
                table: "EnviosOtpInstitucionais",
                column: "OutboxEventId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DesafiosVerificacaoCliente",
                schema: "Saas");

            migrationBuilder.DropTable(
                name: "EnviosOtpInstitucionais",
                schema: "Saas");

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 84, DateTimeKind.Utc).AddTicks(1953));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 84, DateTimeKind.Utc).AddTicks(9951));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 84, DateTimeKind.Utc).AddTicks(9958));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 84, DateTimeKind.Utc).AddTicks(9962));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 84, DateTimeKind.Utc).AddTicks(9969));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 84, DateTimeKind.Utc).AddTicks(9982));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 80, DateTimeKind.Utc).AddTicks(8260));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 81, DateTimeKind.Utc).AddTicks(734));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 81, DateTimeKind.Utc).AddTicks(737));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 81, DateTimeKind.Utc).AddTicks(739));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 81, DateTimeKind.Utc).AddTicks(742));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 81, DateTimeKind.Utc).AddTicks(744));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 85, DateTimeKind.Utc).AddTicks(7170));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 85, DateTimeKind.Utc).AddTicks(8485));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 85, DateTimeKind.Utc).AddTicks(8568));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 85, DateTimeKind.Utc).AddTicks(8571));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 85, DateTimeKind.Utc).AddTicks(8574));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 85, DateTimeKind.Utc).AddTicks(8577));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 83, DateTimeKind.Utc).AddTicks(1572));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 83, DateTimeKind.Utc).AddTicks(3767));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 83, DateTimeKind.Utc).AddTicks(5604));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 83, DateTimeKind.Utc).AddTicks(5608));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 83, DateTimeKind.Utc).AddTicks(5610));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 83, DateTimeKind.Utc).AddTicks(5623));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 82, DateTimeKind.Utc).AddTicks(1090));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 82, DateTimeKind.Utc).AddTicks(5793));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 82, DateTimeKind.Utc).AddTicks(5796));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 82, DateTimeKind.Utc).AddTicks(5797));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 82, DateTimeKind.Utc).AddTicks(5799));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 20, 4, 44, 10, 82, DateTimeKind.Utc).AddTicks(5801));
        }
    }
}
