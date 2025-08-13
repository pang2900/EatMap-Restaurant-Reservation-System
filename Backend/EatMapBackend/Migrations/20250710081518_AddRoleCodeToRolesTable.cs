using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatMapBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleCodeToRolesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RoleCode",
                table: "Roles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "UQ__Roles__RoleCode",
                table: "Roles",
                column: "RoleCode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_Restaurants_RestaurantID",
                table: "Comment",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_Restaurants_RestaurantID",
                table: "Comment");

            migrationBuilder.DropIndex(
                name: "UQ__Roles__RoleCode",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "RoleCode",
                table: "Roles");
        }
    }
}
