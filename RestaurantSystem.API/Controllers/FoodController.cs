using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.API.Models;

namespace RestaurantSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly NhaHangCuaToiContext _context;

        public FoodController(NhaHangCuaToiContext context)
        {
            _context = context;
        }

        // 1. Lấy tất cả món ăn (Kèm tên danh mục)
        // GET: api/Food
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Monan>>> GetFoods()
        {
            return await _context.Monans
                .Include(m => m.MaDmNavigation) // Kèm thông tin danh mục
                .ToListAsync();
        }

        // 2. Lấy món ăn theo ID Danh mục (Để lọc menu sau này)
        // GET: api/Food/ByCategory/1
        [HttpGet("ByCategory/{categoryId}")]
        public async Task<ActionResult<IEnumerable<Monan>>> GetFoodsByCategory(int categoryId)
        {
            return await _context.Monans
                .Where(m => m.MaDm == categoryId)
                .ToListAsync();
        }

        // 3. Thêm món mới
        // POST: api/Food
        [HttpPost]
        public async Task<ActionResult<Monan>> CreateFood(Monan food)
        {
            // Mặc định món mới là đang bán (TrangThai = 1)
            food.TrangThai = 1;
            _context.Monans.Add(food);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFoods), new { id = food.MaMa }, food);
        }

        // 4. Sửa món
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFood(int id, Monan food)
        {
            if (id != food.MaMa) return BadRequest();
            _context.Entry(food).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 5. Xóa món (Thực ra là ẩn món đi chứ không xóa hẳn để giữ lịch sử bill)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var food = await _context.Monans.FindAsync(id);
            if (food == null) return NotFound();

            // Đổi trạng thái sang 0 (Ngưng bán)
            food.TrangThai = 0;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}