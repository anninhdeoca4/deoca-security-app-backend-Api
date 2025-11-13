using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_attendancelog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Longitude",
                table: "AttendanceLogs",
                newName: "CheckOutLongitude");

            migrationBuilder.RenameColumn(
                name: "Latitude",
                table: "AttendanceLogs",
                newName: "CheckOutLatitude");

            migrationBuilder.AddColumn<double>(
                name: "CheckInLatitude",
                table: "AttendanceLogs",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "CheckInLongitude",
                table: "AttendanceLogs",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckInLatitude",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "CheckInLongitude",
                table: "AttendanceLogs");

            migrationBuilder.RenameColumn(
                name: "CheckOutLongitude",
                table: "AttendanceLogs",
                newName: "Longitude");

            migrationBuilder.RenameColumn(
                name: "CheckOutLatitude",
                table: "AttendanceLogs",
                newName: "Latitude");
        }
    }
}
