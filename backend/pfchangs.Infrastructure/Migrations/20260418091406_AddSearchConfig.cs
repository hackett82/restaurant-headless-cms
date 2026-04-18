using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pfchangs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SearchConfig",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PagesEnabled = table.Column<bool>(type: "bit", nullable: false),
                    PromotionsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LocationsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    MaxResultsPerCategory = table.Column<int>(type: "int", nullable: false, defaultValue: 10),
                    MinQueryLength = table.Column<int>(type: "int", nullable: false, defaultValue: 2)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchConfig", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SearchConfig");
        }
    }
}
