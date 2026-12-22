using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations.BarbeariaOperacionalDb
{
    /// <inheritdoc />
    public partial class AdicionarFinalidadeDesafioVerificacaoWhatsApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DesafiosVerificacaoWhatsApp_EmpresaId_TelefoneE164",
                table: "DesafiosVerificacaoWhatsApp");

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

            migrationBuilder.AddColumn<int>(
                name: "Finalidade",
                table: "DesafiosVerificacaoWhatsApp",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 850, DateTimeKind.Utc).AddTicks(2813));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 850, DateTimeKind.Utc).AddTicks(5847));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 850, DateTimeKind.Utc).AddTicks(5853));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 853, DateTimeKind.Utc).AddTicks(8411));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 853, DateTimeKind.Utc).AddTicks(9123));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 853, DateTimeKind.Utc).AddTicks(9125));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 853, DateTimeKind.Utc).AddTicks(9131));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 853, DateTimeKind.Utc).AddTicks(9132));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 853, DateTimeKind.Utc).AddTicks(9133));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 855, DateTimeKind.Utc).AddTicks(595));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 855, DateTimeKind.Utc).AddTicks(1592));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 855, DateTimeKind.Utc).AddTicks(1598));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 848, DateTimeKind.Utc).AddTicks(8109));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4375));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4385));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4389));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4413));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4425));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000007"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4430));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000008"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4435));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000009"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4443));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000010"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4448));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000011"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 849, DateTimeKind.Utc).AddTicks(4452));

            migrationBuilder.InsertData(
                table: "ProfissionalServicos",
                columns: new[] { "Id", "Ativo", "DataAtualizacao", "DataCadastro", "DataVinculo", "DuracaoPersonalizada", "EmpresaId", "ProfissionalId", "ServicoId", "ValorPersonalizado" },
                values: new object[,]
                {
                    { new Guid("075db4e4-f070-4ec7-b6bc-02064d6ecf36"), 3, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4060), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4059), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("5acbade2-363d-4c93-b747-713b87b69bac"), 3, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4047), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4047), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111114"), 90m },
                    { new Guid("6070df64-1f5d-4d93-9696-dffd5db76063"), 3, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4050), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4049), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("607137cf-af16-4f5e-b848-33fe625f2ca0"), 1, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(2399), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(2393), 25, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("7212ad15-633f-40de-bdea-e0d4f261c1e5"), 1, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4040), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4036), 35, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111112"), 70m },
                    { new Guid("72f1b2b2-bd09-4af3-90c8-d1c61ed222e0"), 3, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4063), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4062), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111116"), 90m },
                    { new Guid("dadfa5f4-3916-434d-9eaf-32fef7c4c921"), 3, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4045), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4044), 40, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111113"), 80m },
                    { new Guid("f865d0b8-e1bd-4704-9e81-3f95b3ec1f34"), 3, null, new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4066), new DateTime(2026, 12, 22, 3, 54, 8, 852, DateTimeKind.Utc).AddTicks(4065), 10, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111"), 50m }
                });

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7109));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7145));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7148));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7151));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7162));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7165));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7167));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 3, 54, 8, 851, DateTimeKind.Utc).AddTicks(7170));

            migrationBuilder.CreateIndex(
                name: "IX_DesafiosVerificacaoWhatsApp_EmpresaId_TelefoneE164_Finalidade",
                table: "DesafiosVerificacaoWhatsApp",
                columns: new[] { "EmpresaId", "TelefoneE164", "Finalidade" },
                unique: true,
                filter: "[Status] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DesafiosVerificacaoWhatsApp_EmpresaId_TelefoneE164_Finalidade",
                table: "DesafiosVerificacaoWhatsApp");

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("075db4e4-f070-4ec7-b6bc-02064d6ecf36"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("5acbade2-363d-4c93-b747-713b87b69bac"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("6070df64-1f5d-4d93-9696-dffd5db76063"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("607137cf-af16-4f5e-b848-33fe625f2ca0"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("7212ad15-633f-40de-bdea-e0d4f261c1e5"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("72f1b2b2-bd09-4af3-90c8-d1c61ed222e0"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("dadfa5f4-3916-434d-9eaf-32fef7c4c921"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("f865d0b8-e1bd-4704-9e81-3f95b3ec1f34"));

            migrationBuilder.DropColumn(
                name: "Finalidade",
                table: "DesafiosVerificacaoWhatsApp");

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
        }
    }
}
