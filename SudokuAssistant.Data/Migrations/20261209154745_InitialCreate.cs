using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SudokuAssistant.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SudokuPuzzles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Signature = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SudokuPuzzles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CellData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ColumnIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    RowIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<int>(type: "INTEGER", nullable: false),
                    PuzzleDataId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CellData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CellData_SudokuPuzzles_PuzzleDataId",
                        column: x => x.PuzzleDataId,
                        principalTable: "SudokuPuzzles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CellData_PuzzleDataId",
                table: "CellData",
                column: "PuzzleDataId");

            migrationBuilder.CreateIndex(
                name: "IX_SudokuPuzzles_Signature",
                table: "SudokuPuzzles",
                column: "Signature",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CellData");

            migrationBuilder.DropTable(
                name: "SudokuPuzzles");
        }
    }
}
