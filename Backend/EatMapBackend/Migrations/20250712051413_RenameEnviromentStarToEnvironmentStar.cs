using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatMapBackend.Migrations
{
    /// <inheritdoc />
    public partial class RenameEnviromentStarToEnvironmentStar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EnviromentStar",
                table: "Comment",
                newName: "EnvironmentStar");

            migrationBuilder.AddColumn<int>(
                name: "MenuId",
                table: "ItemOption",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantPhotos_RestaurantID",
                table: "RestaurantPhotos",
                column: "RestaurantID");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantHours_RestaurantID",
                table: "RestaurantHours",
                column: "RestaurantID");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantDescriptions_RestaurantID",
                table: "RestaurantDescriptions",
                column: "RestaurantID");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantCategoryMap_CategoryID",
                table: "RestaurantCategoryMap",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_RestaurantID",
                table: "Menu",
                column: "RestaurantID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOption_MenuId",
                table: "ItemOption",
                column: "MenuId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_Members_MemberID",
                table: "Comment",
                column: "MemberID",
                principalTable: "Members",
                principalColumn: "MemberID");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOption_Menu_MenuId",
                table: "ItemOption",
                column: "MenuId",
                principalTable: "Menu",
                principalColumn: "MenuID");

            migrationBuilder.AddForeignKey(
                name: "FK_Menu_Restaurants_RestaurantID",
                table: "Menu",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantCategoryMap_Categories_CategoryID",
                table: "RestaurantCategoryMap",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantCategoryMap_Restaurants_RestaurantID",
                table: "RestaurantCategoryMap",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantDescriptions_Restaurants_RestaurantID",
                table: "RestaurantDescriptions",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantHours_Restaurants_RestaurantID",
                table: "RestaurantHours",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantPhotos_Restaurants_RestaurantID",
                table: "RestaurantPhotos",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_Members_MemberID",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOption_Menu_MenuId",
                table: "ItemOption");

            migrationBuilder.DropForeignKey(
                name: "FK_Menu_Restaurants_RestaurantID",
                table: "Menu");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantCategoryMap_Categories_CategoryID",
                table: "RestaurantCategoryMap");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantCategoryMap_Restaurants_RestaurantID",
                table: "RestaurantCategoryMap");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantDescriptions_Restaurants_RestaurantID",
                table: "RestaurantDescriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantHours_Restaurants_RestaurantID",
                table: "RestaurantHours");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantPhotos_Restaurants_RestaurantID",
                table: "RestaurantPhotos");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantPhotos_RestaurantID",
                table: "RestaurantPhotos");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantHours_RestaurantID",
                table: "RestaurantHours");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantDescriptions_RestaurantID",
                table: "RestaurantDescriptions");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantCategoryMap_CategoryID",
                table: "RestaurantCategoryMap");

            migrationBuilder.DropIndex(
                name: "IX_Menu_RestaurantID",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_ItemOption_MenuId",
                table: "ItemOption");

            migrationBuilder.DropColumn(
                name: "MenuId",
                table: "ItemOption");

            migrationBuilder.RenameColumn(
                name: "EnvironmentStar",
                table: "Comment",
                newName: "EnviromentStar");
        }
    }
}
