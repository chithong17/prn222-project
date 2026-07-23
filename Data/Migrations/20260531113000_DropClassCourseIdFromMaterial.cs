using Fapanese.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fapanese.Data.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260531113000_DropClassCourseIdFromMaterial")]
    public partial class DropClassCourseIdFromMaterial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.material', 'class_course_id') IS NOT NULL
BEGIN
    INSERT INTO dbo.class_material (class_course_id, material_id, AssignedAt, Deadline)
    SELECT m.class_course_id, m.Id, COALESCE(m.CreatedAt, SYSDATETIME()), NULL
    FROM dbo.material m
    WHERE m.class_course_id IS NOT NULL
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.class_material cm
          WHERE cm.class_course_id = m.class_course_id
            AND cm.material_id = m.Id
      );
END");

            migrationBuilder.DropForeignKey(
                name: "FK_material_class_course_class_course_id",
                table: "material");

            migrationBuilder.DropIndex(
                name: "IX_material_class_course_id",
                table: "material");

            migrationBuilder.DropColumn(
                name: "class_course_id",
                table: "material");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "class_course_id",
                table: "material",
                type: "bigint",
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE m
SET class_course_id = cm.class_course_id
FROM dbo.material m
INNER JOIN dbo.class_material cm ON cm.material_id = m.Id
WHERE m.class_course_id IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_material_class_course_id",
                table: "material",
                column: "class_course_id");

            migrationBuilder.AddForeignKey(
                name: "FK_material_class_course_class_course_id",
                table: "material",
                column: "class_course_id",
                principalTable: "class_course",
                principalColumn: "Id");
        }
    }
}
