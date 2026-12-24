using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations.BarbeariaOperacionalDb
{
    /// <inheritdoc />
    public partial class AjustarIndiceAutorizacaoCadastroPublico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AutorizacoesCadastroClientePublico_DesafioId",
                table: "AutorizacoesCadastroClientePublico");

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("151dbc6f-5ba6-4840-85c5-cb31ec7cf45a"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("4c4c4e09-32df-44b3-9c29-2075a033e693"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("61d98753-07f6-4340-9d93-3dda1cd66225"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("7b12e448-9468-40cc-83e0-f064e4c7a39a"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("b4f26764-d825-49ff-abad-e56551e5e824"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("c6a8d72c-4247-4705-8e01-23c95fb12438"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("ca59eb12-0526-4566-a7e7-805f70b945cb"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("ca702741-5aaa-4943-8302-64f016320208"));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 119, DateTimeKind.Utc).AddTicks(248));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 119, DateTimeKind.Utc).AddTicks(3084));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 119, DateTimeKind.Utc).AddTicks(3088));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 131, DateTimeKind.Utc).AddTicks(6284));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 131, DateTimeKind.Utc).AddTicks(7354));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 131, DateTimeKind.Utc).AddTicks(7357));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 131, DateTimeKind.Utc).AddTicks(7359));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 131, DateTimeKind.Utc).AddTicks(7367));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 131, DateTimeKind.Utc).AddTicks(7369));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 133, DateTimeKind.Utc).AddTicks(1031));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 133, DateTimeKind.Utc).AddTicks(2201));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 133, DateTimeKind.Utc).AddTicks(2203));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 116, DateTimeKind.Utc).AddTicks(9771));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8586));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8597));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8603));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8644));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8657));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000007"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8662));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000008"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8666));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000009"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8675));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000010"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8680));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000011"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 117, DateTimeKind.Utc).AddTicks(8684));

            migrationBuilder.InsertData(
                table: "ProfissionalServicos",
                columns: new[] { "Id", "Ativo", "DataAtualizacao", "DataCadastro", "DataVinculo", "DuracaoPersonalizada", "EmpresaId", "ProfissionalId", "ServicoId", "ValorPersonalizado" },
                values: new object[,]
                {
                    { new Guid("09fbe57d-1839-463b-a13e-15151011387d"), 3, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4916), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4915), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111114"), 90m },
                    { new Guid("0a4ce393-e6ef-4237-b046-dca545ef6cb9"), 3, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4920), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4919), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("42db9e31-f9d3-40de-9a63-730d881f3ede"), 1, null, new DateTime(2026, 12, 24, 3, 5, 31, 121, DateTimeKind.Utc).AddTicks(1386), new DateTime(2026, 12, 24, 3, 5, 31, 121, DateTimeKind.Utc).AddTicks(1370), 25, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("61c4bd78-5976-45ec-a07e-e6c0fdd98315"), 3, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4942), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4941), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111116"), 90m },
                    { new Guid("652f9893-a09f-4311-930b-377c2b3bbb25"), 3, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4948), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4947), 10, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("8beae255-14a9-4819-bc45-a998da547360"), 3, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4912), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4908), 40, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111113"), 80m },
                    { new Guid("b4fff74b-7bcd-41c6-8ec5-47e53b5740ce"), 3, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4938), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4934), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("cb58aded-b44c-422e-aff2-44dc1c35e215"), 1, null, new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4900), new DateTime(2026, 12, 24, 3, 5, 31, 129, DateTimeKind.Utc).AddTicks(4828), 35, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111112"), 70m }
                });

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(684));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3868));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3882));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3886));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3914));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3930));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3934));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3937));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 24, 3, 5, 31, 120, DateTimeKind.Utc).AddTicks(3940));

            migrationBuilder.CreateIndex(
                name: "UX_AutorizacoesCadastroClientePublico_EmpresaId_DesafioId",
                table: "AutorizacoesCadastroClientePublico",
                columns: new[] { "EmpresaId", "DesafioId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_AutorizacoesCadastroClientePublico_EmpresaId_DesafioId",
                table: "AutorizacoesCadastroClientePublico");

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("09fbe57d-1839-463b-a13e-15151011387d"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("0a4ce393-e6ef-4237-b046-dca545ef6cb9"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("42db9e31-f9d3-40de-9a63-730d881f3ede"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("61c4bd78-5976-45ec-a07e-e6c0fdd98315"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("652f9893-a09f-4311-930b-377c2b3bbb25"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("8beae255-14a9-4819-bc45-a998da547360"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("b4fff74b-7bcd-41c6-8ec5-47e53b5740ce"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("cb58aded-b44c-422e-aff2-44dc1c35e215"));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 270, DateTimeKind.Utc).AddTicks(5119));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 270, DateTimeKind.Utc).AddTicks(7990));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 270, DateTimeKind.Utc).AddTicks(7995));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 275, DateTimeKind.Utc).AddTicks(4486));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 275, DateTimeKind.Utc).AddTicks(5723));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 275, DateTimeKind.Utc).AddTicks(5727));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 275, DateTimeKind.Utc).AddTicks(5728));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 275, DateTimeKind.Utc).AddTicks(5737));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 275, DateTimeKind.Utc).AddTicks(5739));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 277, DateTimeKind.Utc).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 277, DateTimeKind.Utc).AddTicks(8400));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 277, DateTimeKind.Utc).AddTicks(8403));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 267, DateTimeKind.Utc).AddTicks(4325));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2774));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2793));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2824));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2876));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2899));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000007"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2905));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000008"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2910));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000009"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2916));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000010"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2924));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000011"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 269, DateTimeKind.Utc).AddTicks(2930));

            migrationBuilder.InsertData(
                table: "ProfissionalServicos",
                columns: new[] { "Id", "Ativo", "DataAtualizacao", "DataCadastro", "DataVinculo", "DuracaoPersonalizada", "EmpresaId", "ProfissionalId", "ServicoId", "ValorPersonalizado" },
                values: new object[,]
                {
                    { new Guid("151dbc6f-5ba6-4840-85c5-cb31ec7cf45a"), 3, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1861), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1860), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111114"), 90m },
                    { new Guid("4c4c4e09-32df-44b3-9c29-2075a033e693"), 3, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1865), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1864), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("61d98753-07f6-4340-9d93-3dda1cd66225"), 3, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1911), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1910), 10, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("7b12e448-9468-40cc-83e0-f064e4c7a39a"), 3, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1907), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1906), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111116"), 90m },
                    { new Guid("b4f26764-d825-49ff-abad-e56551e5e824"), 3, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1903), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1899), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("c6a8d72c-4247-4705-8e01-23c95fb12438"), 3, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1857), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1856), 40, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111113"), 80m },
                    { new Guid("ca59eb12-0526-4566-a7e7-805f70b945cb"), 1, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1852), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(1839), 35, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111112"), 70m },
                    { new Guid("ca702741-5aaa-4943-8302-64f016320208"), 1, null, new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(99), new DateTime(2026, 12, 22, 19, 30, 9, 273, DateTimeKind.Utc).AddTicks(87), 25, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), 50m }
                });

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 271, DateTimeKind.Utc).AddTicks(8622));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1930));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1938));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1949));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1954));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1974));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1977));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1981));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 22, 19, 30, 9, 272, DateTimeKind.Utc).AddTicks(1984));

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesCadastroClientePublico_DesafioId",
                table: "AutorizacoesCadastroClientePublico",
                column: "DesafioId",
                unique: true);
        }
    }
}
