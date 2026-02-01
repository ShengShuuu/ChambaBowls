using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChambaBowls.Migrations
{
    /// <inheritdoc />
    public partial class AddTwoFactorResendAvailableAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TwoFactorResendAvailableAt",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: -1,
                column: "TwoFactorResendAvailableAt",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TwoFactorResendAvailableAt",
                table: "Users");
        }
    }
}
