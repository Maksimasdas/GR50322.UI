using GR50322.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public ProductController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        [Route("Catalog")]
        [Route("Catalog/{category}")]
        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            var categoriesResponse = await _categoryService.GetCategoryListAsync();
            if (!categoriesResponse.Success)
                return NotFound(categoriesResponse.ErrorMessage);

            ViewData["categories"] = categoriesResponse.Data;

            var currentCategory = category == null
                ? "Все"
                : categoriesResponse.Data.FirstOrDefault(c => c.NormalizedName == category)?.Name;

            ViewData["currentCategory"] = currentCategory;
            ViewData["categoryNormalizedName"] = category;

            var productResponse = await _productService.GetProductListAsync(category, pageNo);
            if (!productResponse.Success)
                ViewData["Error"] = productResponse.ErrorMessage;

            //Передаем всю модель, а не только Items
            return View(productResponse.Data);
        }
    }
}