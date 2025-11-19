using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoItemApi.Migrations
{
    /// <inheritdoc />
    public partial class many : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlunoTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlunoTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CursoTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CursoTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AlunoCursoTable",
                columns: table => new
                {
                    AlunoId = table.Column<int>(type: "int", nullable: false),
                    CursoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlunoCursoTable", x => new { x.AlunoId, x.CursoId });
                    table.ForeignKey(
                        name: "FK_AlunoCursoTable_AlunoTable_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "AlunoTable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlunoCursoTable_CursoTable_CursoId",
                        column: x => x.CursoId,
                        principalTable: "CursoTable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TodoTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoTable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TodoTable_UsuariosTable_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "UsuariosTable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlunoCursoTable_CursoId",
                table: "AlunoCursoTable",
                column: "CursoId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoTable_UsuarioId",
                table: "TodoTable",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlunoCursoTable");

            migrationBuilder.DropTable(
                name: "TodoTable");

            migrationBuilder.DropTable(
                name: "AlunoTable");

            migrationBuilder.DropTable(
                name: "CursoTable");

            migrationBuilder.DropTable(
                name: "UsuariosTable");
        }
    }
}
