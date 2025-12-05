using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuranSystem.Migrations
{
    /// <inheritdoc />
    public partial class FinalDatabaseSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgressRecord_Student_StudentId",
                table: "ProgressRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_Student_Halaqa_HalaqaId",
                table: "Student");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Student",
                table: "Student");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProgressRecord",
                table: "ProgressRecord");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Halaqa",
                table: "Halaqa");

            migrationBuilder.RenameTable(
                name: "Student",
                newName: "Students");

            migrationBuilder.RenameTable(
                name: "ProgressRecord",
                newName: "ProgressRecords");

            migrationBuilder.RenameTable(
                name: "Halaqa",
                newName: "Halaqat");

            migrationBuilder.RenameIndex(
                name: "IX_Student_HalaqaId",
                table: "Students",
                newName: "IX_Students_HalaqaId");

            migrationBuilder.RenameIndex(
                name: "IX_ProgressRecord_StudentId",
                table: "ProgressRecords",
                newName: "IX_ProgressRecords_StudentId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SurahAndAyat",
                table: "ProgressRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "ProgressRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherName",
                table: "Halaqat",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProgressRecords",
                table: "ProgressRecords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Halaqat",
                table: "Halaqat",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressRecords_Students_StudentId",
                table: "ProgressRecords",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Halaqat_HalaqaId",
                table: "Students",
                column: "HalaqaId",
                principalTable: "Halaqat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgressRecords_Students_StudentId",
                table: "ProgressRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Halaqat_HalaqaId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProgressRecords",
                table: "ProgressRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Halaqat",
                table: "Halaqat");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "Student");

            migrationBuilder.RenameTable(
                name: "ProgressRecords",
                newName: "ProgressRecord");

            migrationBuilder.RenameTable(
                name: "Halaqat",
                newName: "Halaqa");

            migrationBuilder.RenameIndex(
                name: "IX_Students_HalaqaId",
                table: "Student",
                newName: "IX_Student_HalaqaId");

            migrationBuilder.RenameIndex(
                name: "IX_ProgressRecords_StudentId",
                table: "ProgressRecord",
                newName: "IX_ProgressRecord_StudentId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Student",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SurahAndAyat",
                table: "ProgressRecord",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "ProgressRecord",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TeacherName",
                table: "Halaqa",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Student",
                table: "Student",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProgressRecord",
                table: "ProgressRecord",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Halaqa",
                table: "Halaqa",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressRecord_Student_StudentId",
                table: "ProgressRecord",
                column: "StudentId",
                principalTable: "Student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_Halaqa_HalaqaId",
                table: "Student",
                column: "HalaqaId",
                principalTable: "Halaqa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
