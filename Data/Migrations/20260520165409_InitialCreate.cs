using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fapanese.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "character_entity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Character = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Romaji = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CharType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_character_entity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "course",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    course_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imgUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    price = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    duration = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_course", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "invalidated_tokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    expiry_time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invalidated_tokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "otp_tokens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OtpCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Used = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_otp_tokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                columns: table => new
                {
                    PermName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permissions", x => x.PermName);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.RoleName);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lesson",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    course_id = table.Column<long>(type: "bigint", nullable: false),
                    lesson_title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    order_index = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lesson", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lesson_course_course_id",
                        column: x => x.course_id,
                        principalTable: "course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Overview",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    course_id = table.Column<long>(type: "bigint", nullable: false),
                    overview_title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Overview", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Overview_course_course_id",
                        column: x => x.course_id,
                        principalTable: "course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                columns: table => new
                {
                    PermissionsPermName = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    RolesRoleName = table.Column<string>(type: "nvarchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_permissions", x => new { x.PermissionsPermName, x.RolesRoleName });
                    table.ForeignKey(
                        name: "FK_role_permissions_permissions_PermissionsPermName",
                        column: x => x.PermissionsPermName,
                        principalTable: "permissions",
                        principalColumn: "PermName",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_role_permissions_roles_RolesRoleName",
                        column: x => x.RolesRoleName,
                        principalTable: "roles",
                        principalColumn: "RoleName",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lecturers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Expertise = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AvtUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lecturers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_lecturers_users_Id",
                        column: x => x.Id,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AvtUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    StudentCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_students_users_Id",
                        column: x => x.Id,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_roles", x => new { x.UserId, x.RoleName });
                    table.ForeignKey(
                        name: "FK_user_roles_roles_RoleName",
                        column: x => x.RoleName,
                        principalTable: "roles",
                        principalColumn: "RoleName",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_roles_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LessonPart",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonPart", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonPart_Lesson_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "Lesson",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OverviewPart",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    overview_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OverviewPart", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OverviewPart_Overview_overview_id",
                        column: x => x.overview_id,
                        principalTable: "Overview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "class_course",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    class_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    semester = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    course_id = table.Column<long>(type: "bigint", nullable: false),
                    lecturer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_class_course", x => x.Id);
                    table.ForeignKey(
                        name: "FK_class_course_course_course_id",
                        column: x => x.course_id,
                        principalTable: "course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_class_course_lecturers_lecturer_id",
                        column: x => x.lecturer_id,
                        principalTable: "lecturers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "material",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    lecturer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_material", x => x.Id);
                    table.ForeignKey(
                        name: "FK_material_lecturers_lecturer_id",
                        column: x => x.lecturer_id,
                        principalTable: "lecturers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "progress",
                columns: table => new
                {
                    student_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    percent_complete = table.Column<int>(type: "int", nullable: false),
                    last_accessed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_progress", x => new { x.student_id, x.lesson_id });
                    table.ForeignKey(
                        name: "FK_progress_Lesson_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "Lesson",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_progress_students_student_id",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_course",
                columns: table => new
                {
                    student_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    course_id = table.Column<long>(type: "bigint", nullable: false),
                    enroll_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_course", x => new { x.student_id, x.course_id });
                    table.ForeignKey(
                        name: "FK_student_course_course_course_id",
                        column: x => x.course_id,
                        principalTable: "course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_student_course_students_student_id",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Grammar",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    lesson_part_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    explanation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grammar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Grammar_LessonPart_lesson_part_id",
                        column: x => x.lesson_part_id,
                        principalTable: "LessonPart",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "Question",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    question_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    option_a = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    option_b = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    option_c = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    option_d = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    correct_answer = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    fill_answer = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    lesson_part_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Question_LessonPart_lesson_part_id",
                        column: x => x.lesson_part_id,
                        principalTable: "LessonPart",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Vocabulary",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    lesson_part_id = table.Column<long>(type: "bigint", nullable: false),
                    word_kana = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    word_kanji = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    romaji = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    meaning = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    word_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vocabulary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vocabulary_LessonPart_lesson_part_id",
                        column: x => x.lesson_part_id,
                        principalTable: "LessonPart",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinalExam",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    overview_part_id = table.Column<long>(type: "bigint", nullable: true),
                    exam_title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    semester = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalExam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalExam_OverviewPart_overview_part_id",
                        column: x => x.overview_part_id,
                        principalTable: "OverviewPart",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MiddleExam",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    overview_part_id = table.Column<long>(type: "bigint", nullable: true),
                    exam_title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    semester = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MiddleExam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MiddleExam_OverviewPart_overview_part_id",
                        column: x => x.overview_part_id,
                        principalTable: "OverviewPart",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SpeakingExam",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    overview_part_id = table.Column<long>(type: "bigint", nullable: true),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingExam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingExam_OverviewPart_overview_part_id",
                        column: x => x.overview_part_id,
                        principalTable: "OverviewPart",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "student_class",
                columns: table => new
                {
                    student_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    class_course_id = table.Column<long>(type: "bigint", nullable: false),
                    enroll_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_class", x => new { x.student_id, x.class_course_id });
                    table.ForeignKey(
                        name: "FK_student_class_class_course_class_course_id",
                        column: x => x.class_course_id,
                        principalTable: "class_course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_student_class_students_student_id",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "class_material",
                columns: table => new
                {
                    class_course_id = table.Column<long>(type: "bigint", nullable: false),
                    material_id = table.Column<long>(type: "bigint", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_class_material", x => new { x.class_course_id, x.material_id });
                    table.ForeignKey(
                        name: "FK_class_material_class_course_class_course_id",
                        column: x => x.class_course_id,
                        principalTable: "class_course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_class_material_material_material_id",
                        column: x => x.material_id,
                        principalTable: "material",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "material_submission",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    student_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    material_id = table.Column<long>(type: "bigint", nullable: false),
                    class_course_id = table.Column<long>(type: "bigint", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SubmissionText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmissionLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Score = table.Column<double>(type: "float", nullable: true),
                    Feedback = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_material_submission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_material_submission_class_course_class_course_id",
                        column: x => x.class_course_id,
                        principalTable: "class_course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_material_submission_material_material_id",
                        column: x => x.material_id,
                        principalTable: "material",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_material_submission_students_student_id",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrammarDetail",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    grammar_id = table.Column<long>(type: "bigint", nullable: false),
                    structure = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    meaning = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    example_sentence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    example_meaning = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrammarDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrammarDetail_Grammar_grammar_id",
                        column: x => x.grammar_id,
                        principalTable: "Grammar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinalExamQuestion",
                columns: table => new
                {
                    FinalExamsId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionsId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalExamQuestion", x => new { x.FinalExamsId, x.QuestionsId });
                    table.ForeignKey(
                        name: "FK_FinalExamQuestion_FinalExam_FinalExamsId",
                        column: x => x.FinalExamsId,
                        principalTable: "FinalExam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalExamQuestion_Question_QuestionsId",
                        column: x => x.QuestionsId,
                        principalTable: "Question",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MiddleExamQuestion",
                columns: table => new
                {
                    MiddleExamsId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionsId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MiddleExamQuestion", x => new { x.MiddleExamsId, x.QuestionsId });
                    table.ForeignKey(
                        name: "FK_MiddleExamQuestion_MiddleExam_MiddleExamsId",
                        column: x => x.MiddleExamsId,
                        principalTable: "MiddleExam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MiddleExamQuestion_Question_QuestionsId",
                        column: x => x.QuestionsId,
                        principalTable: "Question",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Speaking",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    speaking_exam_id = table.Column<long>(type: "bigint", nullable: true),
                    topic = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    img_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    passage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    passage_romaji = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    passage_meaning = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Speaking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Speaking_SpeakingExam_speaking_exam_id",
                        column: x => x.speaking_exam_id,
                        principalTable: "SpeakingExam",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SpeakingQuestion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    speaking_id = table.Column<long>(type: "bigint", nullable: false),
                    question = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    question_romaji = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    question_meaning = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    answer = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    answer_romaji = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    answer_meaning = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingQuestion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingQuestion_Speaking_speaking_id",
                        column: x => x.speaking_id,
                        principalTable: "Speaking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_class_course_course_id",
                table: "class_course",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "IX_class_course_lecturer_id",
                table: "class_course",
                column: "lecturer_id");

            migrationBuilder.CreateIndex(
                name: "IX_class_material_material_id",
                table: "class_material",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "IX_course_code",
                table: "course",
                column: "code",
                unique: true,
                filter: "[code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FinalExam_overview_part_id",
                table: "FinalExam",
                column: "overview_part_id");

            migrationBuilder.CreateIndex(
                name: "IX_FinalExamQuestion_QuestionsId",
                table: "FinalExamQuestion",
                column: "QuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_Grammar_lesson_part_id",
                table: "Grammar",
                column: "lesson_part_id");

            migrationBuilder.CreateIndex(
                name: "IX_GrammarDetail_grammar_id",
                table: "GrammarDetail",
                column: "grammar_id");

            migrationBuilder.CreateIndex(
                name: "IX_Lesson_course_id",
                table: "Lesson",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "IX_LessonPart_lesson_id",
                table: "LessonPart",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_LessonSubPart_lesson_part_id",
                table: "LessonSubPart",
                column: "lesson_part_id");

            migrationBuilder.CreateIndex(
                name: "IX_material_lecturer_id",
                table: "material",
                column: "lecturer_id");

            migrationBuilder.CreateIndex(
                name: "IX_material_submission_class_course_id",
                table: "material_submission",
                column: "class_course_id");

            migrationBuilder.CreateIndex(
                name: "IX_material_submission_material_id",
                table: "material_submission",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "IX_material_submission_student_id",
                table: "material_submission",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "IX_MiddleExam_overview_part_id",
                table: "MiddleExam",
                column: "overview_part_id");

            migrationBuilder.CreateIndex(
                name: "IX_MiddleExamQuestion_QuestionsId",
                table: "MiddleExamQuestion",
                column: "QuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_Overview_course_id",
                table: "Overview",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "IX_OverviewPart_overview_id",
                table: "OverviewPart",
                column: "overview_id");

            migrationBuilder.CreateIndex(
                name: "IX_progress_lesson_id",
                table: "progress",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_Question_lesson_part_id",
                table: "Question",
                column: "lesson_part_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_permissions_RolesRoleName",
                table: "role_permissions",
                column: "RolesRoleName");

            migrationBuilder.CreateIndex(
                name: "IX_Speaking_speaking_exam_id",
                table: "Speaking",
                column: "speaking_exam_id");

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingExam_overview_part_id",
                table: "SpeakingExam",
                column: "overview_part_id");

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingQuestion_speaking_id",
                table: "SpeakingQuestion",
                column: "speaking_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_class_class_course_id",
                table: "student_class",
                column: "class_course_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_course_course_id",
                table: "student_course",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_RoleName",
                table: "user_roles",
                column: "RoleName");

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vocabulary_lesson_part_id",
                table: "Vocabulary",
                column: "lesson_part_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "character_entity");

            migrationBuilder.DropTable(
                name: "class_material");

            migrationBuilder.DropTable(
                name: "FinalExamQuestion");

            migrationBuilder.DropTable(
                name: "GrammarDetail");

            migrationBuilder.DropTable(
                name: "invalidated_tokens");

            migrationBuilder.DropTable(
                name: "LessonSubPart");

            migrationBuilder.DropTable(
                name: "material_submission");

            migrationBuilder.DropTable(
                name: "MiddleExamQuestion");

            migrationBuilder.DropTable(
                name: "otp_tokens");

            migrationBuilder.DropTable(
                name: "progress");

            migrationBuilder.DropTable(
                name: "role_permissions");

            migrationBuilder.DropTable(
                name: "SpeakingQuestion");

            migrationBuilder.DropTable(
                name: "student_class");

            migrationBuilder.DropTable(
                name: "student_course");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "Vocabulary");

            migrationBuilder.DropTable(
                name: "FinalExam");

            migrationBuilder.DropTable(
                name: "Grammar");

            migrationBuilder.DropTable(
                name: "material");

            migrationBuilder.DropTable(
                name: "MiddleExam");

            migrationBuilder.DropTable(
                name: "Question");

            migrationBuilder.DropTable(
                name: "permissions");

            migrationBuilder.DropTable(
                name: "Speaking");

            migrationBuilder.DropTable(
                name: "class_course");

            migrationBuilder.DropTable(
                name: "students");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "LessonPart");

            migrationBuilder.DropTable(
                name: "SpeakingExam");

            migrationBuilder.DropTable(
                name: "lecturers");

            migrationBuilder.DropTable(
                name: "Lesson");

            migrationBuilder.DropTable(
                name: "OverviewPart");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "Overview");

            migrationBuilder.DropTable(
                name: "course");
        }
    }
}
