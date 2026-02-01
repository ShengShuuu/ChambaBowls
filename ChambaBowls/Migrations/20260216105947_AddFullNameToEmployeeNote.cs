using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChambaBowls.Migrations
{
    /// <inheritdoc />
    public partial class AddFullNameToEmployeeNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FaceDescriptor",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "FiledByName",
                table: "EmployeeNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "EmployeeNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FiledByName",
                table: "EmployeeNotes");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "EmployeeNotes");

            migrationBuilder.AddColumn<string>(
                name: "FaceDescriptor",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: -1,
                column: "FaceDescriptor",
                value: null);
        }
    }
}
