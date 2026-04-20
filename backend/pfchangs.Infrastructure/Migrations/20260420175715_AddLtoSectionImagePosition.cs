using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pfchangs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLtoSectionImagePosition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePosition",
                table: "LtoSections",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "above");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePosition",
                table: "LtoSections");
        }
    }
}
