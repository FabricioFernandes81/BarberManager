using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.BarbeariaSaasDb
{
    /// <inheritdoc />
    public partial class AdicionarIndiceUnicoAlteracaoPlanoPendente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 48, DateTimeKind.Utc).AddTicks(1174));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 48, DateTimeKind.Utc).AddTicks(3882));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 48, DateTimeKind.Utc).AddTicks(3890));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 48, DateTimeKind.Utc).AddTicks(4055));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 48, DateTimeKind.Utc).AddTicks(4059));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Assinaturas",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 48, DateTimeKind.Utc).AddTicks(4083));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 44, DateTimeKind.Utc).AddTicks(3587));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 44, DateTimeKind.Utc).AddTicks(6591));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 44, DateTimeKind.Utc).AddTicks(6596));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 44, DateTimeKind.Utc).AddTicks(6598));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 44, DateTimeKind.Utc).AddTicks(6600));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Empresas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 44, DateTimeKind.Utc).AddTicks(6602));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 49, DateTimeKind.Utc).AddTicks(2316));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 49, DateTimeKind.Utc).AddTicks(3719));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 49, DateTimeKind.Utc).AddTicks(3725));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 49, DateTimeKind.Utc).AddTicks(3728));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 49, DateTimeKind.Utc).AddTicks(3732));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Faturas",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 49, DateTimeKind.Utc).AddTicks(3735));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 46, DateTimeKind.Utc).AddTicks(9514));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 47, DateTimeKind.Utc).AddTicks(2038));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 47, DateTimeKind.Utc).AddTicks(2198));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 47, DateTimeKind.Utc).AddTicks(2208));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 47, DateTimeKind.Utc).AddTicks(2210));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Planos",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 47, DateTimeKind.Utc).AddTicks(2230));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 45, DateTimeKind.Utc).AddTicks(9077));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 46, DateTimeKind.Utc).AddTicks(730));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 46, DateTimeKind.Utc).AddTicks(734));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 46, DateTimeKind.Utc).AddTicks(737));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 46, DateTimeKind.Utc).AddTicks(739));

            migrationBuilder.UpdateData(
                schema: "Saas",
                table: "Responsaveis",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 10, 18, 23, 19, 46, DateTimeKind.Utc).AddTicks(741));

            migrationBuilder.CreateIndex(
                name: "IX_AlteracoesPlanoAssinatura_AssinaturaId",
                schema: "Saas",
                table: "AlteracoesPlanoAssinatura",
                column: "AssinaturaId",
                unique: true,
                filter: "[Status] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AlteracoesPlanoAssinatura_AssinaturaId",
                schema: "Saas",
                table: "AlteracoesPlanoAssinatura");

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
        }
    }
}
