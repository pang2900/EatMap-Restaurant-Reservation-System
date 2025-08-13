using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatMapBackend.Migrations
{
    /// <inheritdoc />
    public partial class SetRestaurantIsActiveDefaultToInactive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IsActive",
                table: "Restaurants",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "Inactive",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldDefaultValue: "Active");

            migrationBuilder.AlterColumn<string>(
                name: "RejectReason",
                table: "RestaurantManagerApplication",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantStaff_Restaurants_RestaurantID",
                table: "RestaurantStaff",
                column: "RestaurantID",
                principalTable: "Restaurants",
                principalColumn: "RestaurantID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IsActive",
                table: "Restaurants",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "Active",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldDefaultValue: "Inactive");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantStaff_Restaurants_RestaurantID",
                table: "RestaurantStaff");

            migrationBuilder.AlterColumn<string>(
                name: "RejectReason",
                table: "RestaurantManagerApplication",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
