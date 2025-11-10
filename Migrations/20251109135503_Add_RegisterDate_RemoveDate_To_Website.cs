using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebSiteMonitoring.Migrations
{
    /// <inheritdoc />
    public partial class Add_RegisterDate_RemoveDate_To_Website : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Websites",
                newName: "RegisterDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "RemoveDate",
                table: "Websites",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemoveDate",
                table: "Websites");

            migrationBuilder.RenameColumn(
                name: "RegisterDate",
                table: "Websites",
                newName: "CreatedAt");
        }
    }
}
