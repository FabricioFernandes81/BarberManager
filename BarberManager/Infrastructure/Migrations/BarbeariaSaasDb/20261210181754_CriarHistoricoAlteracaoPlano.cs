using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.BarbeariaSaasDb
{
    /// <inheritdoc />
    public partial class CriarHistoricoAlteracaoPlano : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlteracoesPlanoAssinatura",
                schema: "Saas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssinaturaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanoAnteriorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanoSolicitadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ValorAnterior = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorSolicitado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataSolicitacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEfetivacaoPrevista = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEfetivacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlteracoesPlanoAssinatura", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlteracoesPlanoAssinatura_Assinaturas_AssinaturaId",
                        column: x => x.AssinaturaId,
                        principalSchema: "Saas",
                        principalTable: "Assinaturas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlteracoesPlanoAssinatura_Planos_PlanoAnteriorId",
                        column: x => x.PlanoAnteriorId,
                        principalSchema: "Saas",
                        principalTable: "Planos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlteracoesPlanoAssinatura_Planos_PlanoSolicitadoId",
                        column: x => x.PlanoSolicitadoId,
                        principalSchema: "Saas",
                        principalTable: "Planos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 441, DateTimeKind.Utc).AddTicks(3572));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(94));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(100));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(103));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(106));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(120));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 437, DateTimeKind.Utc).AddTicks(9733));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 438, DateTimeKind.Utc).AddTicks(4113));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 438, DateTimeKind.Utc).AddTicks(4118));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 438, DateTimeKind.Utc).AddTicks(4120));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 438, DateTimeKind.Utc).AddTicks(4123));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 438, DateTimeKind.Utc).AddTicks(4199));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(6483));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(7893));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(7899));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(7905));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(7908));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 442, DateTimeKind.Utc).AddTicks(7911));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 440, DateTimeKind.Utc).AddTicks(4359));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 440, DateTimeKind.Utc).AddTicks(6436));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 440, DateTimeKind.Utc).AddTicks(6549));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 440, DateTimeKind.Utc).AddTicks(6551));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 440, DateTimeKind.Utc).AddTicks(6554));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 440, DateTimeKind.Utc).AddTicks(6587));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 439, DateTimeKind.Utc).AddTicks(5998));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 439, DateTimeKind.Utc).AddTicks(7720));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 439, DateTimeKind.Utc).AddTicks(7723));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 439, DateTimeKind.Utc).AddTicks(7744));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 439, DateTimeKind.Utc).AddTicks(7745));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 17, 53, 439, DateTimeKind.Utc).AddTicks(7747));

            migrationBuilder.CreateIndex(
                name: "IX_AlteracoesPlanoAssinatura_AssinaturaId_DataSolicitacao",
                schema: "Saas",
                table: "AlteracoesPlanoAssinatura",
                columns: new[] { "AssinaturaId", "DataSolicitacao" });

            migrationBuilder.CreateIndex(
                name: "IX_AlteracoesPlanoAssinatura_AssinaturaId_Status",
                schema: "Saas",
                table: "AlteracoesPlanoAssinatura",
                columns: new[] { "AssinaturaId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_AlteracoesPlanoAssinatura_PlanoAnteriorId",
                schema: "Saas",
                table: "AlteracoesPlanoAssinatura",
                column: "PlanoAnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_AlteracoesPlanoAssinatura_PlanoSolicitadoId",
                schema: "Saas",
                table: "AlteracoesPlanoAssinatura",
                column: "PlanoSolicitadoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlteracoesPlanoAssinatura",
                schema: "Saas");

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 561, DateTimeKind.Utc).AddTicks(2619));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4978));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4988));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4993));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4998));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(5016));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 558, DateTimeKind.Utc).AddTicks(764));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 558, DateTimeKind.Utc).AddTicks(4799));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 558, DateTimeKind.Utc).AddTicks(4910));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 558, DateTimeKind.Utc).AddTicks(4912));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 558, DateTimeKind.Utc).AddTicks(4914));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 558, DateTimeKind.Utc).AddTicks(4916));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 568, DateTimeKind.Utc).AddTicks(4122));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 568, DateTimeKind.Utc).AddTicks(5409));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 568, DateTimeKind.Utc).AddTicks(5415));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 568, DateTimeKind.Utc).AddTicks(5419));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 568, DateTimeKind.Utc).AddTicks(5421));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 568, DateTimeKind.Utc).AddTicks(5424));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 560, DateTimeKind.Utc).AddTicks(3714));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 560, DateTimeKind.Utc).AddTicks(5778));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 560, DateTimeKind.Utc).AddTicks(5887));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 560, DateTimeKind.Utc).AddTicks(5890));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 560, DateTimeKind.Utc).AddTicks(5893));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 560, DateTimeKind.Utc).AddTicks(5913));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 559, DateTimeKind.Utc).AddTicks(5641));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 559, DateTimeKind.Utc).AddTicks(7292));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 559, DateTimeKind.Utc).AddTicks(7295));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 559, DateTimeKind.Utc).AddTicks(7308));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 559, DateTimeKind.Utc).AddTicks(7310));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 2, 6, 559, DateTimeKind.Utc).AddTicks(7312));
        }
    }
}
