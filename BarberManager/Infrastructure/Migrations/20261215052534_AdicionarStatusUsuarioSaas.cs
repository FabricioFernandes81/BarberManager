using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarStatusUsuarioSaas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UsuariosSaasStatus",
                schema: "Auth",
                columns: table => new
                {
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataAtualizacaoUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosSaasStatus", x => x.UsuarioId);
                    table.ForeignKey(
                        name: "FK_UsuariosSaasStatus_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalSchema: "Auth",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(304));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(306));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(311));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(313));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 257, DateTimeKind.Utc).AddTicks(5440));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(221));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(230));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(232));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(234));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(293));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(295));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(297));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(300));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(302));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000024"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(314));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000025"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(316));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000026"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(319));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000027"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(320));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000028"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(322));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000029"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(324));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000030"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(481));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000031"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(484));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000032"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(485));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000033"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(487));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000034"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(489));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000035"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(491));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000036"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(492));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000037"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(494));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000038"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(498));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000039"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(499));

            migrationBuilder.InsertData(
                schema: "Auth",
                table: "Permissoes",
                columns: new[] { "Id", "Codigo", "Contexto", "DataAtualizacao", "DataCadastro", "Descricao", "Nome" },
                values: new object[] { new Guid("b0000000-0000-0000-0000-000000000040"), "usuario.alterar_status", "Saas", null, new DateTime(2026, 12, 15, 5, 25, 33, 258, DateTimeKind.Utc).AddTicks(501), "Permite ativar ou desativar usuários internos da plataforma SaaS.", "Ativar e Desativar Usuários SaaS" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UsuariosSaasStatus",
                schema: "Auth");

            migrationBuilder.DeleteData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000040"));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6554));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6555));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6557));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6558));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(3305));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6507));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6512));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6526));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6527));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6542));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6543));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6545));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6546));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6548));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6550));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000024"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6560));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000025"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6561));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000026"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6563));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000027"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6565));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000028"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6568));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000029"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6570));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000030"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6571));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000031"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6647));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000032"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6648));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000033"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6650));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000034"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6651));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000035"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6653));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000036"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6656));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000037"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6658));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000038"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6659));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000039"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 5, 9, 11, 556, DateTimeKind.Utc).AddTicks(6660));
        }
    }
}
