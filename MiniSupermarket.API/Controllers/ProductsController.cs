using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/products
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET /api/products?search=&categoryId=
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? categoryId)
        {
            var query = _context.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim();
                query = query.Where(p => p.ProductName.Contains(kw) || p.Barcode.Contains(kw));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            return Ok(await query.OrderBy(p => p.ProductId).ToListAsync());
        }

        // GET /api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.AsNoTracking().Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            return Ok(product);
        }

        // GET /api/products/barcode/{barcode}
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var code = barcode.Trim();
            var product = await _context.Products.AsNoTracking().Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Barcode == code);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm với mã vạch này!" });
            }

            return Ok(product);
        }

        // POST /api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            newProduct.Barcode = (newProduct.Barcode ?? string.Empty).Trim();

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng (CategoryId) không tồn tại!" });
            }

            if (newProduct.Price < 0 || newProduct.StockQuantity < 0)
            {
                return BadRequest(new { message = "Giá và tồn kho không được âm!" });
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode))
            {
                return Conflict(new { message = "Mã vạch này đã tồn tại!" });
            }

            newProduct.ProductId = 0;
            newProduct.Category = null;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // PUT /api/products/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            var barcode = (dto.Barcode ?? string.Empty).Trim();

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng (CategoryId) không tồn tại!" });
            }

            if (dto.Price < 0 || dto.StockQuantity < 0)
            {
                return BadRequest(new { message = "Giá và tồn kho không được âm!" });
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != id))
            {
                return Conflict(new { message = "Mã vạch này đã tồn tại ở sản phẩm khác!" });
            }

            product.Barcode = barcode;
            product.ProductName = dto.ProductName;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/products/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            if (await _context.OrderDetails.AnyAsync(od => od.ProductId == id))
            {
                return BadRequest(new { message = "Không thể xóa sản phẩm đã phát sinh trong hóa đơn!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
