using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fapanese.Data.Migrations
{
    /// <inheritdoc />
    public partial class DropLessonSubPart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LessonSubPart");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LessonSubPart",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    lesson_part_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonSubPart", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonSubPart_LessonPart_lesson_part_id",
                        column: x => x.lesson_part_id,
                        principalTable: "LessonPart",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LessonSubPart_lesson_part_id",
                table: "LessonSubPart",
                column: "lesson_part_id");
        }
    }
}
