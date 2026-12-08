using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestingPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlignTestManyToManyAndDateTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tests_Directions_DirectionId",
                table: "Tests");

            migrationBuilder.DropForeignKey(
                name: "FK_Tests_Groups_GroupId",
                table: "Tests");

            migrationBuilder.DropForeignKey(
                name: "FK_Tests_Projects_ProjectId",
                table: "Tests");

            migrationBuilder.DropForeignKey(
                name: "FK_Tests_Students_StudentId",
                table: "Tests");

            migrationBuilder.DropTable(
                name: "CourseTest");

            migrationBuilder.DropIndex(
                name: "IX_Tests_DirectionId",
                table: "Tests");

            migrationBuilder.DropIndex(
                name: "IX_Tests_GroupId",
                table: "Tests");

            migrationBuilder.DropIndex(
                name: "IX_Tests_ProjectId",
                table: "Tests");

            migrationBuilder.DropIndex(
                name: "IX_Tests_StudentId",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "DirectionId",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Tests");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 8, 9, 31, 15, 240, DateTimeKind.Utc).AddTicks(2940),
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT",
                oldDefaultValue: new DateTimeOffset(new DateTime(2026, 11, 4, 18, 30, 8, 114, DateTimeKind.Unspecified).AddTicks(3380), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Tests",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 8, 9, 31, 15, 240, DateTimeKind.Utc).AddTicks(7410),
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT",
                oldDefaultValue: new DateTimeOffset(new DateTime(2026, 11, 4, 18, 30, 8, 115, DateTimeKind.Unspecified).AddTicks(8080), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartedAt",
                table: "Attempts",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 8, 9, 31, 15, 243, DateTimeKind.Utc).AddTicks(1420),
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT",
                oldDefaultValue: new DateTimeOffset(new DateTime(2026, 11, 4, 18, 30, 8, 117, DateTimeKind.Unspecified).AddTicks(1240), new TimeSpan(0, 0, 0, 0, 0)));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(2026, 11, 4, 18, 30, 8, 114, DateTimeKind.Unspecified).AddTicks(3380), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2026, 12, 8, 9, 31, 15, 240, DateTimeKind.Utc).AddTicks(2940));

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Tests",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(2026, 11, 4, 18, 30, 8, 115, DateTimeKind.Unspecified).AddTicks(8080), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2026, 12, 8, 9, 31, 15, 240, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.AddColumn<int>(
                name: "DirectionId",
                table: "Tests",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Tests",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "Tests",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Tests",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "StartedAt",
                table: "Attempts",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(2026, 11, 4, 18, 30, 8, 117, DateTimeKind.Unspecified).AddTicks(1240), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2026, 12, 8, 9, 31, 15, 243, DateTimeKind.Utc).AddTicks(1420));

            migrationBuilder.CreateTable(
                name: "CourseTest",
                columns: table => new
                {
                    CoursesId = table.Column<int>(type: "INTEGER", nullable: false),
                    TestsId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTest", x => new { x.CoursesId, x.TestsId });
                    table.ForeignKey(
                        name: "FK_CourseTest_Courses_CoursesId",
                        column: x => x.CoursesId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseTest_Tests_TestsId",
                        column: x => x.TestsId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tests_DirectionId",
                table: "Tests",
                column: "DirectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tests_GroupId",
                table: "Tests",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Tests_ProjectId",
                table: "Tests",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Tests_StudentId",
                table: "Tests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTest_TestsId",
                table: "CourseTest",
                column: "TestsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tests_Directions_DirectionId",
                table: "Tests",
                column: "DirectionId",
                principalTable: "Directions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tests_Groups_GroupId",
                table: "Tests",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tests_Projects_ProjectId",
                table: "Tests",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tests_Students_StudentId",
                table: "Tests",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id");
        }
    }
}
