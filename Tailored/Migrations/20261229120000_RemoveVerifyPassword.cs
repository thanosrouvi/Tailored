using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tailored.Migrations
{
    /// <inheritdoc />
    public partial class RemoveVerifyPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Η στήλη είχε τον κωδικό όπως πληκτρολογήθηκε. Χρειάζεται μόνο στον έλεγχο της φόρμας.
            migrationBuilder.DropColumn(
                name: "VerifyPassword",
                table: "User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VerifyPassword",
                table: "User",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
