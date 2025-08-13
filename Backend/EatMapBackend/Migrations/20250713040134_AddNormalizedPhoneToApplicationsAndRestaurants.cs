using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatMapBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddNormalizedPhoneToApplicationsAndRestaurants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NormalizedPhone",
                table: "Restaurants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedPhone",
                table: "RestaurantManagerApplication",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Restaurants_NormalizedPhone",
                table: "Restaurants",
                column: "NormalizedPhone");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantManagerApplication_NormalizedPhone",
                table: "RestaurantManagerApplication",
                column: "NormalizedPhone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Restaurants_NormalizedPhone",
                table: "Restaurants");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantManagerApplication_NormalizedPhone",
                table: "RestaurantManagerApplication");

            migrationBuilder.DropColumn(
                name: "NormalizedPhone",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "NormalizedPhone",
                table: "RestaurantManagerApplication");
        }
    }
}
