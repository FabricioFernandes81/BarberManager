using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations.BarbeariaOperacionalDb
{
    /// <inheritdoc />
    public partial class AutorizacoesCadastroClientePublico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "AutorizacoesCadastroClientePublico",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesafioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TelefoneE164 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiraEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConsumidoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutorizacoesCadastroClientePublico", x => x.Id);
                });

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
                name: "IX_AutorizacoesCadastroClientePublico_ConsumidoEmUtc",
                table: "AutorizacoesCadastroClientePublico",
                column: "ConsumidoEmUtc");

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesCadastroClientePublico_DesafioId",
                table: "AutorizacoesCadastroClientePublico",
                column: "DesafioId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesCadastroClientePublico_EmpresaId_TelefoneE164_TokenHash",
                table: "AutorizacoesCadastroClientePublico",
                columns: new[] { "EmpresaId", "TelefoneE164", "TokenHash" });

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesCadastroClientePublico_ExpiraEmUtc",
                table: "AutorizacoesCadastroClientePublico",
                column: "ExpiraEmUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutorizacoesCadastroClientePublico");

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
        }
    }
}
