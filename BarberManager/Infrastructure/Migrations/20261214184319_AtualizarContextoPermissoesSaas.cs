using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarContextoPermissoesSaas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Contexto",
                schema: "Auth",
                table: "Permissoes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Contexto",
                schema: "Auth",
                table: "AspNetRoles",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "EhSistema",
                schema: "Auth",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "RolePermissaoDiretas",
                schema: "Auth",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissaoDiretas", x => new { x.RoleId, x.PermissaoId });
                    table.ForeignKey(
                        name: "FK_RolePermissaoDiretas_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "Auth",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissaoDiretas_Permissoes_PermissaoId",
                        column: x => x.PermissaoId,
                        principalSchema: "Auth",
                        principalTable: "Permissoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000001"),
                column: "Contexto",
                value: "Operacional");

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000002"),
                column: "Contexto",
                value: "Operacional");

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000001"),
                columns: new[] { "Contexto", "EhSistema" },
                values: new object[] { "Saas", true });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Operacional", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4593) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Operacional", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4595) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Operacional", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4596) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Operacional", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4601) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(2376) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4297) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4299) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4301) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4303) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4483) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4509) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4511) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4513) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4516) });

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                columns: new[] { "Contexto", "DataCadastro" },
                values: new object[] { "Saas", new DateTime(2026, 12, 14, 18, 43, 18, 852, DateTimeKind.Utc).AddTicks(4518) });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissaoDiretas_PermissaoId",
                schema: "Auth",
                table: "RolePermissaoDiretas",
                column: "PermissaoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissaoDiretas",
                schema: "Auth");

            migrationBuilder.DropColumn(
                name: "Contexto",
                schema: "Auth",
                table: "Permissoes");

            migrationBuilder.DropColumn(
                name: "Contexto",
                schema: "Auth",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "EhSistema",
                schema: "Auth",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1380));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1381));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1383));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1437));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 921, DateTimeKind.Utc).AddTicks(9900));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1342));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1345));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1347));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1348));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1358));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1371));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1373));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1375));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1377));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 11, 27, 19, 26, 42, 922, DateTimeKind.Utc).AddTicks(1378));
        }
    }
}
