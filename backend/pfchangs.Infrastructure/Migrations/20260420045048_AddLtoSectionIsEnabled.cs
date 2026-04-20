using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pfchangs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLtoSectionIsEnabled : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "LtoSections",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Backfill any existing rows that received the wrong default.
            migrationBuilder.Sql("UPDATE LtoSections SET IsEnabled = 1 WHERE IsEnabled = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "LtoSections");
        }
    }
}
