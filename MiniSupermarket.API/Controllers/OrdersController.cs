using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Globalization;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/orders
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST /api/orders/checkout
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] PosOrderCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng trống!" });
            }

            if (request.Items.Any(i => i.Quantity <= 0))
            {
                return BadRequest(new { message = "Số lượng mỗi mặt hàng phải lớn hơn 0!" });
            }

            var username = (request.CashierUsername ?? string.Empty).Trim().ToLower();
            var cashier = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username);
            if (cashier == null)
            {
                return BadRequest(new { message = "Không tìm thấy thu ngân!" });
            }

            if (!cashier.IsActive)
            {
                return BadRequest(new { message = "Tài khoản thu ngân đã bị khóa!" });
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    var phone = request.CustomerPhone.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                    if (customer == null)
                    {
                        return NotFound(new { message = "Không tìm thấy khách hàng với số điện thoại này!" });
                    }
                }

                // Gộp các dòng trùng ProductId
                var lines = request.Items
                    .GroupBy(i => i.ProductId)
                    .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity), UnitPrice = g.First().UnitPrice })
                    .ToList();

                var ids = lines.Select(l => l.ProductId).ToList();
                var products = await _context.Products.Where(p => ids.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                var now = DateTime.Now;
                var order = new Order
                {
                    OrderCode = $"HD-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                    OrderDate = now,
                    CashierUsername = cashier.Username,
                    Status = "Hoàn thành",
                    UserId = cashier.UserId,
                    CustomerId = customer?.CustomerId,
                    OrderDetails = new List<OrderDetail>()
                };

                decimal total = 0;
                int totalItems = 0;
                foreach (var line in lines)
                {
                    if (!products.TryGetValue(line.ProductId, out var product))
                    {
                        return NotFound(new { message = $"Sản phẩm ID {line.ProductId} không tồn tại!" });
                    }

                    if (product.StockQuantity < line.Quantity)
                    {
                        return BadRequest(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' không đủ tồn kho (còn {product.StockQuantity}, cần {line.Quantity})!"
                        });
                    }

                    // Đơn giá lấy theo DB để tránh sai lệch/gian lận từ client
                    decimal lineTotal = product.Price * line.Quantity;
                    product.StockQuantity -= line.Quantity;
                    total += lineTotal;
                    totalItems += line.Quantity;
                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = line.Quantity,
                        UnitPrice = product.Price,
                        LineTotal = lineTotal
                    });
                }

                int rewardPoints = (int)(total / 10000m);
                order.TotalItems = totalItems;
                order.TotalAmount = total;
                order.RewardPoints = rewardPoints;

                // Quy đổi: 10.000đ = 1 điểm tích lũy
                if (customer != null && rewardPoints > 0)
                {
                    customer.RewardPoints += rewardPoints;
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return Ok(new
                {
                    message = "Thanh toán thành công!",
                    orderId = order.OrderId,
                    totalAmount = order.TotalAmount,
                    customerRewardPoints = customer?.RewardPoints
                });
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        // GET /api/orders/quick-report?date=yyyy-MM-dd
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> QuickReport([FromQuery] string? date)
        {
            DateTime day;
            if (string.IsNullOrWhiteSpace(date))
            {
                day = DateTime.Today;
            }
            else if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day))
            {
                return BadRequest(new { message = "Ngày không hợp lệ, định dạng đúng là yyyy-MM-dd!" });
            }

            var from = day.Date;
            var to = from.AddDays(1);

            var orders = _context.Orders.AsNoTracking().Where(o => o.OrderDate >= from && o.OrderDate < to);

            var totalOrders = await orders.CountAsync();
            var totalRevenue = totalOrders == 0 ? 0m : await orders.SumAsync(o => o.TotalAmount);

            var best = await _context.OrderDetails.AsNoTracking()
                .Where(od => od.Order!.OrderDate >= from && od.Order.OrderDate < to)
                .GroupBy(od => od.Product!.ProductName)
                .Select(g => new { Name = g.Key, Qty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Qty)
                .FirstOrDefaultAsync();

            var rawOrders = await orders
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .Select(o => new
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    CashierName = o.User != null ? o.User.FullName : "Nhân viên",
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    ItemCount = o.OrderDetails!.Sum(od => od.Quantity),
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    Details = o.OrderDetails!.Select(od => new
                    {
                        OrderDetailId = od.OrderDetailId,
                        ProductId = od.ProductId,
                        ProductName = od.Product != null ? od.Product.ProductName : "Sản phẩm",
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        LineTotal = od.Quantity * od.UnitPrice
                    }).ToList()
                })
                .ToListAsync();

            var orderList = rawOrders.Select(o => new
            {
                o.OrderId,
                o.OrderDate,
                o.CashierName,
                o.CustomerName,
                o.ItemCount,
                o.TotalAmount,
                o.Status,
                OrderDetails = o.Details,
                Items = o.Details
            }).ToList();

            return Ok(new
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = best == null ? "Không có" : $"{best.Name} ({best.Qty})",
                Orders = orderList
            });
        }
    }

    public class PosOrderCheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public List<PosOrderCheckoutItemDto> Items { get; set; } = new();
    }

    public class PosOrderCheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
