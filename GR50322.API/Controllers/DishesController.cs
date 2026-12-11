using GR50322.API.Data;
using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GR50322.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DishesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DishesController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/Dishes
        [HttpGet]
        public async Task<ActionResult<ResponseData<ProductListModel<Dish>>>> GetDishes(
            string? category,
            int pageNo = 1,
            int pageSize = 3)
        {
            var result = new ResponseData<ProductListModel<Dish>>();

            // Фильтрация по категории
            var data = _context.Dishes
                .Include(d => d.Category)
                .Where(d => String.IsNullOrEmpty(category) || d.Category.NormalizedName.Equals(category));

            // Подсчет страниц
            int totalPages = (int)Math.Ceiling(data.Count() / (double)pageSize);

            if (pageNo > totalPages && totalPages > 0)
                pageNo = totalPages;

            // Создание объекта ProductListModel
            var listData = new ProductListModel<Dish>()
            {
                Items = await data
                    .Skip((pageNo - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            result.Data = listData;

            if (!data.Any())
            {
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
            }
            else
            {
                result.Success = true;
            }

            return result;
        }

        [HttpPost("{id}/image")]
        public async Task<IActionResult> SaveImage(int id, IFormFile image)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null)
            {
                return NotFound("Блюдо не найдено");
            }

            // Путь к папке wwwroot/Images
            var imagesPath = Path.Combine(_env.WebRootPath, "Images");

            // Генерируем случайное имя файла
            var randomName = Path.GetRandomFileName();
            var extension = Path.GetExtension(image.FileName);
            var fileName = Path.ChangeExtension(randomName, extension);
            var filePath = Path.Combine(imagesPath, fileName);

            // Сохраняем файл на диск
            using (var stream = System.IO.File.OpenWrite(filePath))
            {
                await image.CopyToAsync(stream);
            }

            // Формируем URL (используем порт 7002)
            var host = $"{Request.Scheme}://{Request.Host}";
            var url = $"{host}/Images/{fileName}";

            // Обновляем объект в БД
            dish.Image = url;
            await _context.SaveChangesAsync();

            return Ok();
        }

        // POST: api/Dishes
        [HttpPost]
        public async Task<ActionResult<Dish>> CreateDish(Dish dish)
        {
            if (dish == null) return BadRequest();

            // Очищаем навигационное свойство, чтобы EF не создал дубликат категории
            dish.Category = null;

            _context.Dishes.Add(dish);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDishes), new { id = dish.Id }, dish);
        }

        // GET: api/Dishes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Dish>> GetDish(int id)
        {
            var dish = await _context.Dishes.Include(d => d.Category).FirstOrDefaultAsync(d => d.Id == id);
            if (dish == null) return NotFound();
            return dish;
        }

        // PUT: api/Dishes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDish(int id, Dish dish)
        {
            if (id != dish.Id) return BadRequest();

            // Очищаем навигационное свойство, чтобы EF не создал дубликат категории
            dish.Category = null;

            _context.Entry(dish).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Dishes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDish(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null) return NotFound();

            _context.Dishes.Remove(dish);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}