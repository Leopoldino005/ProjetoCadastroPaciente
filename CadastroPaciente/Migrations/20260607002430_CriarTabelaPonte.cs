using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CadastroPaciente.Migrations
{
    /// <inheritdoc />
    public partial class CriarTabelaPonte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PacienteDoenca");

            migrationBuilder.CreateTable(
                name: "PacienteDoencas",
                columns: table => new
                {
                    PacienteId = table.Column<int>(type: "INTEGER", nullable: false),
                    DoencaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacienteDoencas", x => new { x.PacienteId, x.DoencaId });
                    table.ForeignKey(
                        name: "FK_PacienteDoencas_Doencas_DoencaId",
                        column: x => x.DoencaId,
                        principalTable: "Doencas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PacienteDoencas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PacienteDoencas_DoencaId",
                table: "PacienteDoencas",
                column: "DoencaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PacienteDoencas");

            migrationBuilder.CreateTable(
                name: "PacienteDoenca",
                columns: table => new
                {
                    DoencasId = table.Column<int>(type: "INTEGER", nullable: false),
                    PacientesId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacienteDoenca", x => new { x.DoencasId, x.PacientesId });
                    table.ForeignKey(
                        name: "FK_PacienteDoenca_Doencas_DoencasId",
                        column: x => x.DoencasId,
                        principalTable: "Doencas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PacienteDoenca_Pacientes_PacientesId",
                        column: x => x.PacientesId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PacienteDoenca_PacientesId",
                table: "PacienteDoenca",
                column: "PacientesId");
        }
    }
}
