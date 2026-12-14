using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarPermissoesSaas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7949));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7951));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7953));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7954));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(5381));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7911));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7913));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7915));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7917));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7936));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7938));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7939));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7944));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7946));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7948));

            migrationBuilder.InsertData(
                schema: "Auth",
                table: "Permissoes",
                columns: new[] { "Id", "Codigo", "Contexto", "DataAtualizacao", "DataCadastro", "Descricao", "Nome" },
                values: new object[,]
                {
                    { new Guid("b0000000-0000-0000-0000-000000000024"), "plano.visualizar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7956), "Permite consultar e listar planos.", "Visualizar Planos" },
                    { new Guid("b0000000-0000-0000-0000-000000000025"), "plano.criar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7960), "Permite cadastrar novos planos.", "Criar Planos" },
                    { new Guid("b0000000-0000-0000-0000-000000000026"), "plano.editar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7962), "Permite alterar planos cadastrados.", "Editar Planos" },
                    { new Guid("b0000000-0000-0000-0000-000000000027"), "plano.desativar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7963), "Permite desativar planos.", "Desativar Planos" },
                    { new Guid("b0000000-0000-0000-0000-000000000028"), "plano.reativar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7965), "Permite reativar planos.", "Reativar Planos" },
                    { new Guid("b0000000-0000-0000-0000-000000000029"), "modulo.visualizar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7966), "Permite consultar módulos disponíveis.", "Visualizar Módulos" },
                    { new Guid("b0000000-0000-0000-0000-000000000030"), "fatura.visualizar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7968), "Permite consultar faturas.", "Visualizar Faturas" },
                    { new Guid("b0000000-0000-0000-0000-000000000031"), "assinatura.visualizar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7969), "Permite consultar assinaturas.", "Visualizar Assinaturas" },
                    { new Guid("b0000000-0000-0000-0000-000000000032"), "assinatura.alterar_plano", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7971), "Permite alterar o plano de uma assinatura.", "Alterar Plano da Assinatura" },
                    { new Guid("b0000000-0000-0000-0000-000000000033"), "pagamento.visualizar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7974), "Permite consultar pagamentos e tentativas.", "Visualizar Pagamentos" },
                    { new Guid("b0000000-0000-0000-0000-000000000034"), "pagamento.registrar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7975), "Permite registrar tentativas de pagamento.", "Registrar Pagamentos" },
                    { new Guid("b0000000-0000-0000-0000-000000000035"), "pagamento.iniciar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7977), "Permite iniciar pagamentos de faturas.", "Iniciar Pagamentos" },
                    { new Guid("b0000000-0000-0000-0000-000000000036"), "dashboard.visualizar", "Saas", null, new DateTime(2026, 12, 14, 19, 30, 47, 250, DateTimeKind.Utc).AddTicks(7978), "Permite consultar indicadores e histórico do SaaS.", "Visualizar Dashboard" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000029"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000030"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000031"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000032"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000033"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000034"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000035"));

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000036"));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4593));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4595));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4596));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4601));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(2376));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4297));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4299));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4301));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4303));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4483));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4509));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4511));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4513));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4516));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4518));
        }
    }
}
