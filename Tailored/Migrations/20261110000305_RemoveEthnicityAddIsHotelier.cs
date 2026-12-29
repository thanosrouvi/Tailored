using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tailored.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEthnicityAddIsHotelier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ethnicity",
                table: "User");

            migrationBuilder.AddColumn<bool>(
                name: "IsHotelier",
                table: "User",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsHotelier",
                table: "User");

            migrationBuilder.AddColumn<string>(
                name: "Ethnicity",
                table: "User",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }
    }
}
