using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.BarbeariaSaasDb
{
    /// <inheritdoc />
    public partial class AdicionarAlteracaoPlanoPendenteAssinatura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataEfetivacaoPlano",
                schema: "Saas",
                table: "Assinaturas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PlanoIdPendente",
                schema: "Saas",
                table: "Assinaturas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorPendente",
                schema: "Saas",
                table: "Assinaturas",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                columns: new[] { "DataCadastro", "DataEfetivacaoPlano", "PlanoIdPendente", "ValorPendente" },
                values: new object[] { new DateTime(2026, 12, 10, 18, 2, 6, 561, DateTimeKind.Utc).AddTicks(2619), null, null, null });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                columns: new[] { "DataCadastro", "DataEfetivacaoPlano", "PlanoIdPendente", "ValorPendente" },
                values: new object[] { new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4978), null, null, null });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                columns: new[] { "DataCadastro", "DataEfetivacaoPlano", "PlanoIdPendente", "ValorPendente" },
                values: new object[] { new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4988), null, null, null });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                columns: new[] { "DataCadastro", "DataEfetivacaoPlano", "PlanoIdPendente", "ValorPendente" },
                values: new object[] { new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4993), null, null, null });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                columns: new[] { "DataCadastro", "DataEfetivacaoPlano", "PlanoIdPendente", "ValorPendente" },
                values: new object[] { new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(4998), null, null, null });

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "DataCadastro", "DataEfetivacaoPlano", "PlanoIdPendente", "ValorPendente" },
                values: new object[] { new DateTime(2026, 12, 10, 18, 2, 6, 567, DateTimeKind.Utc).AddTicks(5016), null, null, null });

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

            migrationBuilder.CreateIndex(
                name: "IX_Assinaturas_PlanoIdPendente",
                schema: "Saas",
                table: "Assinaturas",
                column: "PlanoIdPendente");

            migrationBuilder.AddForeignKey(
                name: "FK_Assinaturas_Planos_PlanoIdPendente",
                schema: "Saas",
                table: "Assinaturas",
                column: "PlanoIdPendente",
                principalSchema: "Saas",
                principalTable: "Planos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assinaturas_Planos_PlanoIdPendente",
                schema: "Saas",
                table: "Assinaturas");

            migrationBuilder.DropIndex(
                name: "IX_Assinaturas_PlanoIdPendente",
                schema: "Saas",
                table: "Assinaturas");

            migrationBuilder.DropColumn(
                name: "DataEfetivacaoPlano",
                schema: "Saas",
                table: "Assinaturas");

            migrationBuilder.DropColumn(
                name: "PlanoIdPendente",
                schema: "Saas",
                table: "Assinaturas");

            migrationBuilder.DropColumn(
                name: "ValorPendente",
                schema: "Saas",
                table: "Assinaturas");

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(7785));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(9783));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(9789));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(9792));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(9799));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(9805));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 474, DateTimeKind.Utc).AddTicks(3156));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 474, DateTimeKind.Utc).AddTicks(5452));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 474, DateTimeKind.Utc).AddTicks(5455));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 474, DateTimeKind.Utc).AddTicks(5457));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 474, DateTimeKind.Utc).AddTicks(5459));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 474, DateTimeKind.Utc).AddTicks(5462));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 477, DateTimeKind.Utc).AddTicks(4799));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 477, DateTimeKind.Utc).AddTicks(6007));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 477, DateTimeKind.Utc).AddTicks(6012));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 477, DateTimeKind.Utc).AddTicks(6113));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 477, DateTimeKind.Utc).AddTicks(6116));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 477, DateTimeKind.Utc).AddTicks(6119));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(279));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(2313));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(2404));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(2407));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(2409));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 476, DateTimeKind.Utc).AddTicks(2415));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 475, DateTimeKind.Utc).AddTicks(3431));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 475, DateTimeKind.Utc).AddTicks(4861));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 475, DateTimeKind.Utc).AddTicks(4864));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 475, DateTimeKind.Utc).AddTicks(4866));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 475, DateTimeKind.Utc).AddTicks(4867));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 27, 24, 475, DateTimeKind.Utc).AddTicks(4869));
        }
    }
}
