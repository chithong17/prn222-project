using Fapanese.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fapanese.Data.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260531110000_AddClassCourseIdToMaterial")]
    public partial class AddClassCourseIdToMaterial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE material SET [type] = 2 WHERE [type] = 1");
            migrationBuilder.Sql("UPDATE material SET [type] = 1 WHERE [type] = 0");

            migrationBuilder.AddColumn<long>(
                name: "class_course_id",
                table: "material",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_material_class_course_id",
                table: "material",
                column: "class_course_id");

            migrationBuilder.AddForeignKey(
                name: "FK_material_class_course_class_course_id",
                table: "material",
                column: "class_course_id",
                principalTable: "class_course",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_material_class_course_class_course_id",
                table: "material");

            migrationBuilder.DropIndex(
                name: "IX_material_class_course_id",
                table: "material");

            migrationBuilder.DropColumn(
                name: "class_course_id",
                table: "material");

            migrationBuilder.Sql("UPDATE material SET [type] = 0 WHERE [type] = 1");
            migrationBuilder.Sql("UPDATE material SET [type] = 1 WHERE [type] = 2");
        }
    }
}
