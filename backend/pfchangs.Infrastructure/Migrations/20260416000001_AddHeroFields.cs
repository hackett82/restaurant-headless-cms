using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pfchangs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHeroFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HeroHeadline",
                table: "Pages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroSubheading",
                table: "Pages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroCTAPrimaryText",
                table: "Pages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroCTAPrimaryUrl",
                table: "Pages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroCTASecondaryText",
                table: "Pages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroCTASecondaryUrl",
                table: "Pages",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "HeroHeadline", table: "Pages");
            migrationBuilder.DropColumn(name: "HeroSubheading", table: "Pages");
            migrationBuilder.DropColumn(name: "HeroCTAPrimaryText", table: "Pages");
            migrationBuilder.DropColumn(name: "HeroCTAPrimaryUrl", table: "Pages");
            migrationBuilder.DropColumn(name: "HeroCTASecondaryText", table: "Pages");
            migrationBuilder.DropColumn(name: "HeroCTASecondaryUrl", table: "Pages");
        }
    }
}
