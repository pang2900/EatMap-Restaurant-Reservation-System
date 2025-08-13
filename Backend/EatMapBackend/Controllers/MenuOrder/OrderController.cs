using EatMapBackend.Dtos;
using EatMapBackend.Dtos.Order;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EatMapBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public OrderController(EatMapV2Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 建立新訂單
        /// </summary>
        /// <param name="createOrderDto">建立訂單所需的資料</param>
        /// <returns>成功或失敗的結果</returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            // TODO: 替換為從 JWT Token 或其他身份驗證機制中獲取的真實使用者 ID
            var currentUserId = 1;

            if (createOrderDto == null || !createOrderDto.Items.Any())
            {
                return BadRequest("訂單內容不得為空");
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var totalAmount = 0;
                    var orderDetails = new List<OrderDetail>();

                    foreach (var itemDto in createOrderDto.Items)
                    {
                        var menuItem = await _context.Menus.FindAsync(itemDto.MenuItemId);
                        if (menuItem == null)
                        {
                            await transaction.RollbackAsync();
                            return BadRequest($"菜單項目 ID {itemDto.MenuItemId} 不存在");
                        }

                        var itemTotalPrice = menuItem.Price;
                        var orderDetailOptions = new List<OrderDetailOption>();

                        if (itemDto.OptionIds != null && itemDto.OptionIds.Any())
                        {
                            foreach (var itemOptionId in itemDto.OptionIds)
                            {
                                var itemOption = await _context.ItemOptions.FindAsync(itemOptionId);
                                if (itemOption == null)
                                {
                                    await transaction.RollbackAsync();
                                    return BadRequest($"加購選項 ID {itemOptionId} 不存在");
                                }
                                itemTotalPrice += itemOption.Price;
                                orderDetailOptions.Add(new OrderDetailOption 
                                {
                                    ItemOptionId = itemOptionId,
                                    Quantity = 1, // 暫定為1
                                    PriceSnapshot = itemOption.Price
                                });
                            }
                        }

                        totalAmount += itemTotalPrice;
                        orderDetails.Add(new OrderDetail
                        {
                            MenuId = itemDto.MenuItemId,
                            MenuNameSnapshot = menuItem.Name,
                            Quantity = 1, // 暫定為1
                            UnitPriceSnapshot = itemTotalPrice, // 包含選項的總單價
                            OrderDetailOptions = orderDetailOptions
                        });
                    }

                    var order = new Order
                    {
                        MemberId = currentUserId,
                        RestaurantId = createOrderDto.RestaurantId,
                        OrderTime = DateTime.UtcNow,
                        OrderStatus = "已成立",
                        TotalAmount = totalAmount,
                        OrderDetails = orderDetails,
                        IsPaid = false,
                        PaymentStatus = "待付款"
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new { OrderId = order.OrderId, Message = "訂單建立成功" });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    // 在真實應用中，應該記錄錯誤日誌
                    return StatusCode(500, $"建立訂單時發生內部錯誤: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 查詢我的所有訂單
        /// </summary>
        /// <returns>該使用者的訂單列表</returns>
        [HttpGet("my-orders")]
        public async Task<ActionResult<List<OrderViewModelDto>>> GetMyOrders()
        {
            // TODO: 替換為從 JWT Token 或其他身份驗證機制中獲取的真實使用者 ID
            var currentUserId = 1;

            var orders = await _context.Orders
                .Where(o => o.MemberId == currentUserId)
                .Include(o => o.Restaurant)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.OrderDetailOptions)
                        .ThenInclude(odo => odo.ItemOption)
                .OrderByDescending(o => o.OrderTime)
                .Select(o => new OrderViewModelDto
                {
                    OrderId = o.OrderId,
                    RestaurantName = o.Restaurant.Name,
                    OrderDate = o.OrderTime,
                    TotalAmount = o.TotalAmount,
                    Status = o.OrderStatus,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailViewModelDto
                    {
                        MenuItemName = od.MenuNameSnapshot,
                        Quantity = od.Quantity,
                        Price = od.UnitPriceSnapshot,
                        SelectedOptions = od.OrderDetailOptions.Select(odo => odo.ItemOption.OptionName).ToList()
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }

        /// <summary>
        /// (店家) 查詢餐廳訂單
        /// </summary>
        /// <param name="restaurantId">餐廳 ID</param>
        /// <param name="status">訂單狀態 (可選)</param>
        /// <param name="paging">分頁參數</param>
        /// <returns>該餐廳的訂單列表</returns>
        [HttpGet("restaurant/{restaurantId}")]
        public async Task<ActionResult<PagedResult<RestaurantOrderViewDto>>> GetRestaurantOrders(int restaurantId, [FromQuery] string status, [FromQuery] PagingParameters paging)
        {
            // TODO: 驗證發出請求的使用者是否為該餐廳的管理員

            var query = _context.Orders
                .Where(o => o.RestaurantId == restaurantId)
                .AsQueryable();

            // 根據狀態篩選
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.OrderStatus == status);
            }

            // 排序
            query = query.OrderByDescending(o => o.OrderTime);

            // 取得總數
            var totalCount = await query.CountAsync();

            // 分頁
            var pagedQuery = query
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize);

            var orders = await pagedQuery
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.OrderDetailOptions)
                        .ThenInclude(odo => odo.ItemOption)
                .Select(o => new RestaurantOrderViewDto
                {
                    OrderId = o.OrderId,
                    MemberId = o.MemberId,
                    OrderDate = o.OrderTime,
                    TotalAmount = o.TotalAmount,
                    OrderStatus = o.OrderStatus,
                    PaymentStatus = o.PaymentStatus,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailViewModelDto
                    {
                        MenuItemName = od.MenuNameSnapshot,
                        Quantity = od.Quantity,
                        Price = od.UnitPriceSnapshot,
                        SelectedOptions = od.OrderDetailOptions.Select(odo => odo.ItemOption.OptionName).ToList()
                    }).ToList()
                })
                .ToListAsync();

            var result = new PagedResult<RestaurantOrderViewDto>(
                orders,
                totalCount,
                paging.PageNumber,
                paging.PageSize
            );

            return Ok(result);
        }

        /// <summary>
        /// (店家) 更新訂單狀態
        /// </summary>
        /// <param name="orderId">訂單 ID</param>
        /// <param name="updateStatusDto">新的訂單狀態</param>
        /// <returns>更新成功或失敗的結果</returns>
        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusDto updateStatusDto)
        {
            var order = await _context.Orders.FindAsync(orderId);

            if (order == null)
            {
                return NotFound("找不到指定的訂單");
            }

            // TODO: 驗證發出請求的使用者是否為該餐廳的管理員
            // 例如: if (order.RestaurantId != currentUser.RestaurantId) { return Forbid(); }

            // 這裡可以加入更複雜的狀態轉換邏輯
            // 例如: 檢查狀態是否為有效的下一步狀態
            order.OrderStatus = updateStatusDto.Status;
            order.UpdatedAt = DateTime.UtcNow;

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Orders.Any(e => e.OrderId == orderId))
                {
                    return NotFound();
                }
                else
                {                    throw;
                }
            }

            return NoContent();
        }
    }
}
