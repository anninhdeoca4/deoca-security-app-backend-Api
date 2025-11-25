using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fix_Code : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_Employees_EmployeeId",
                table: "AttendanceLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employees",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceLogs_EmployeeId",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "AttendanceLogs");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "Employees",
                newName: "MSNV");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_Code",
                table: "Employees",
                newName: "IX_Employees_MSNV");

            migrationBuilder.AddColumn<string>(
                name: "MSHT",
                table: "Employees",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MSHT",
                table: "AttendanceLogs",
                type: "character varying(10)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employees",
                table: "Employees",
                column: "MSHT");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_MSHT",
                table: "Employees",
                column: "MSHT",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceLogs_MSHT",
                table: "AttendanceLogs",
                column: "MSHT");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_Employees_MSHT",
                table: "AttendanceLogs",
                column: "MSHT",
                principalTable: "Employees",
                principalColumn: "MSHT",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_Employees_MSHT",
                table: "AttendanceLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employees",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_MSHT",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceLogs_MSHT",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "MSHT",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "MSHT",
                table: "AttendanceLogs");

            migrationBuilder.RenameColumn(
                name: "MSNV",
                table: "Employees",
                newName: "Code");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_MSNV",
                table: "Employees",
                newName: "IX_Employees_Code");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Employees",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "AttendanceLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employees",
                table: "Employees",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceLogs_EmployeeId",
                table: "AttendanceLogs",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_Employees_EmployeeId",
                table: "AttendanceLogs",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
