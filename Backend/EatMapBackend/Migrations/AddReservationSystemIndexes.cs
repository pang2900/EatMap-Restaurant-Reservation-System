using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatMapBackend.Migrations
{
    /// <summary>
    /// 為預約系統添加索引以提升效能
    /// </summary>
    public partial class AddReservationSystemIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 為 ReservationNew 表添加複合索引，優化餐廳+時間查詢
            migrationBuilder.CreateIndex(
                name: "IX_ReservationNew_Restaurant_Time_Status",
                table: "ReservationNew",
                columns: new[] { "RestaurantId", "ReservationTime", "Status" });

            // 為 TimeSlot 表添加複合索引，優化餐廳+時間+可用性查詢
            migrationBuilder.CreateIndex(
                name: "IX_TimeSlot_Restaurant_StartTime_Available",
                table: "TimeSlot",
                columns: new[] { "RestaurantId", "StartTime", "IsActive" });

            // 為 Payment 表添加索引，優化交易ID查詢
            migrationBuilder.CreateIndex(
                name: "IX_Payment_TransactionId_Status",
                table: "Payment",
                columns: new[] { "TransactionId", "Status" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 刪除添加的索引
            migrationBuilder.DropIndex(
                name: "IX_ReservationNew_Restaurant_Time_Status",
                table: "ReservationNew");

            migrationBuilder.DropIndex(
                name: "IX_TimeSlot_Restaurant_StartTime_Available",
                table: "TimeSlot");

            migrationBuilder.DropIndex(
                name: "IX_Payment_TransactionId_Status",
                table: "Payment");
        }
    }
}