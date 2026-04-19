using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pfchangs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCarouselPlacements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ButtonPlacement",
                table: "CarouselSlides",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Center");

            migrationBuilder.AddColumn<string>(
                name: "TextPlacement",
                table: "CarouselSlides",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "TopCenter");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ButtonPlacement",
                table: "CarouselSlides");

            migrationBuilder.DropColumn(
                name: "TextPlacement",
                table: "CarouselSlides");
        }
    }
}
