using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarNomeUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Nome",
                schema: "Auth",
                table: "AspNetUsers",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2503));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2504));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2506));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2510));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 520, DateTimeKind.Utc).AddTicks(9671));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2448));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2451));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2453));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2454));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2471));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2494));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2496));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2497));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2500));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2501));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000024"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2512));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000025"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2599));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000026"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2602));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000027"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2603));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000028"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2605));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000029"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2606));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000030"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2608));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000031"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2611));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000032"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2613));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000033"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2614));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000034"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2616));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000035"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2618));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000036"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2619));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000037"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 15, 4, 54, 31, 521, DateTimeKind.Utc).AddTicks(2621));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nome",
                schema: "Auth",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4483));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4485));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4487));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4488));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(2210));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4443));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4449));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4450));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4452));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4470));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4471));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4473));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4478));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4480));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4482));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000024"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4490));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000025"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4493));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000026"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4496));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000027"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4497));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000028"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4499));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000029"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4500));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000030"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4502));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000031"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4503));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000032"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4505));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000033"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4508));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000034"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4510));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000035"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4511));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000036"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4513));

            migrationBuilder.UpdateData(
                schema: "Auth",
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000037"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 14, 20, 17, 17, 403, DateTimeKind.Utc).AddTicks(4514));
        }
    }
}
