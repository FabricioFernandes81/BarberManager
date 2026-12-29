using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations.BarbeariaOperacionalDb
{
    /// <inheritdoc />
    public partial class AutorizacoesAgendamentoPublico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "AutorizacoesAgendamentoPublico",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataHoraInicio = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiraEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConsumidoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutorizacoesAgendamentoPublico", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 45, DateTimeKind.Utc).AddTicks(5343));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 46, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "CategoriasServicos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 46, DateTimeKind.Utc).AddTicks(1078));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 51, DateTimeKind.Utc).AddTicks(1155));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 51, DateTimeKind.Utc).AddTicks(1896));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 51, DateTimeKind.Utc).AddTicks(1898));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 51, DateTimeKind.Utc).AddTicks(1911));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 51, DateTimeKind.Utc).AddTicks(1913));

            migrationBuilder.UpdateData(
                table: "HorariosFuncionamento",
                keyColumn: "Id",
                keyValue: new Guid("81000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 51, DateTimeKind.Utc).AddTicks(1914));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 53, DateTimeKind.Utc).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 53, DateTimeKind.Utc).AddTicks(6558));

            migrationBuilder.UpdateData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 53, DateTimeKind.Utc).AddTicks(6576));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 41, DateTimeKind.Utc).AddTicks(4243));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7079));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7114));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7119));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000005"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7123));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000006"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7139));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000007"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7153));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000008"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7157));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000009"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7167));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000010"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7172));

            migrationBuilder.UpdateData(
                table: "Profissionais",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000011"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 43, DateTimeKind.Utc).AddTicks(7176));

            migrationBuilder.InsertData(
                table: "ProfissionalServicos",
                columns: new[] { "Id", "Ativo", "DataAtualizacao", "DataCadastro", "DataVinculo", "DuracaoPersonalizada", "EmpresaId", "ProfissionalId", "ServicoId", "ValorPersonalizado" },
                values: new object[,]
                {
                    { new Guid("09627be0-4eac-40f3-94fa-dcd4acf2b6ac"), 3, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5360), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5359), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("3318f29c-4111-4ff9-91ef-5312473bd775"), 1, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5351), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5347), 35, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111112"), 70m },
                    { new Guid("66ce1fb4-6273-4616-b683-4900702ba0aa"), 3, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5382), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5381), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111116"), 90m },
                    { new Guid("67ea571a-ab50-48a8-9043-51726f27f305"), 3, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5379), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5377), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111115"), 90m },
                    { new Guid("ab8c3761-9c4d-46ea-87c9-ad294cf2cae9"), 3, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5355), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5354), 40, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111113"), 80m },
                    { new Guid("d98ff856-f576-4db0-914c-00a2bd4c1371"), 3, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5357), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5357), 45, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111114"), 90m },
                    { new Guid("e823f5f6-8614-4ce5-9121-3e38fbdc7e5e"), 1, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(4024), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(4007), 25, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), 50m },
                    { new Guid("f4739587-ec3c-4675-93ce-32121843b86b"), 3, null, new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5385), new DateTime(2026, 12, 29, 4, 28, 21, 49, DateTimeKind.Utc).AddTicks(5384), 10, new Guid("50000000-0000-0000-0000-000000000001"), new Guid("91000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111"), 50m }
                });

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(1656));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4363));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4380));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4385));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4389));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4404));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4408));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4411));

            migrationBuilder.UpdateData(
                table: "Servicos",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "DataCadastro",
                value: new DateTime(2026, 12, 29, 4, 28, 21, 47, DateTimeKind.Utc).AddTicks(4436));

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesAgendamentoPublico_ConsumidoEmUtc",
                table: "AutorizacoesAgendamentoPublico",
                column: "ConsumidoEmUtc");

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesAgendamentoPublico_EmpresaId_ClienteId",
                table: "AutorizacoesAgendamentoPublico",
                columns: new[] { "EmpresaId", "ClienteId" });

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacoesAgendamentoPublico_ExpiraEmUtc",
                table: "AutorizacoesAgendamentoPublico",
                column: "ExpiraEmUtc");

            migrationBuilder.CreateIndex(
                name: "UX_AutorizacoesAgendamentoPublico_EmpresaId_TokenHash",
                table: "AutorizacoesAgendamentoPublico",
                columns: new[] { "EmpresaId", "TokenHash" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutorizacoesAgendamentoPublico");

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("09627be0-4eac-40f3-94fa-dcd4acf2b6ac"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("3318f29c-4111-4ff9-91ef-5312473bd775"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("66ce1fb4-6273-4616-b683-4900702ba0aa"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("67ea571a-ab50-48a8-9043-51726f27f305"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("ab8c3761-9c4d-46ea-87c9-ad294cf2cae9"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("d98ff856-f576-4db0-914c-00a2bd4c1371"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("e823f5f6-8614-4ce5-9121-3e38fbdc7e5e"));

            migrationBuilder.DeleteData(
                table: "ProfissionalServicos",
                keyColumn: "Id",
                keyValue: new Guid("f4739587-ec3c-4675-93ce-32121843b86b"));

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
        }
    }
}
