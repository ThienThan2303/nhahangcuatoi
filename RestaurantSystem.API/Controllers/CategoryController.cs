using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.API.Models;

namespace RestaurantSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly NhaHangCuaToiContext _context;

        public CategoryController(NhaHangCuaToiContext context)
        {
            _context = context;
        }

        // 1. Lấy tất cả danh mục
        // GET: api/Category
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Danhmuc>>> GetCategories()
        {
            return await _context.Danhmucs.ToListAsync();
        }

        // 2. Thêm danh mục mới
        // POST: api/Category
        [HttpPost]
        public async Task<ActionResult<Danhmuc>> CreateCategory(Danhmuc category)
        {
            _context.Danhmucs.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategories), new { id = category.MaDm }, category);
        }

        // 3. Sửa danh mục
        // PUT: api/Category/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, Danhmuc category)
        {
            if (id != category.MaDm) return BadRequest();

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Danhmucs.Any(e => e.MaDm == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 4. Xóa danh mục
        // DELETE: api/Category/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Danhmucs.FindAsync(id);
            if (category == null) return NotFound();

            _context.Danhmucs.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}