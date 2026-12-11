using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.Services
{
    public class MemoryProductService : IProductService
    {
        private readonly ICategoryService _categoryService;
        private readonly IConfiguration _config;

        List<Dish> _dishes;
        List<Category> _categories;

        public MemoryProductService([FromServices] IConfiguration config, ICategoryService categoryService)
        {
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            _config = config;
            SetupData();
        }

        private void SetupData()
        {
            _dishes = new List<Dish>
    {
        new Dish {Id = 1, Name="Суп-Харчо", Description = "Очень острый, невкусный",
            Calories = 200, Image="Images/Суп.jpg",
            CategoryId = _categories.Find(c => c.NormalizedName == "soups").Id},

        new Dish {Id = 2, Name="Борщ", Description = "Много сала, без сметаны",
            Calories = 330, Image="Images/Борщ.jpg",
            CategoryId = _categories.Find(c => c.NormalizedName == "soups").Id},

        new Dish {Id = 3, Name="" +
        "Котлета пожарская", Description = "Хлеб - 80%, Морковь - 20%",
            Calories = 635, Image="Images/Котлета.jpg",
            CategoryId = _categories.Find(c => c.NormalizedName == "main-dishes").Id},

        new Dish {Id = 4, Name="Макароны по-флотски", Description = "С охотничей колбаской",
            Calories = 524, Image="Images/Макароны.jpg",
            CategoryId = _categories.Find(c => c.NormalizedName == "main-dishes").Id},

        new Dish {Id = 5, Name="Компот", Description = "Быстро растворимый, 2 литра",
            Calories = 180, Image="Images/Компот.jpg",
            CategoryId = _categories.Find(c => c.NormalizedName == "drinks").Id}
    };
            foreach (var dish in _dishes)
            {
                dish.Category = _categories.FirstOrDefault(c => c.Id == dish.CategoryId);
            }
        }

        public Task<ResponseData<ProductListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var result = new ResponseData<ProductListModel<Dish>>();

            int? categoryId = null;

            if (categoryNormalizedName != null)
            {
                categoryId = _categories
                    .Find(c => c.NormalizedName.Equals(categoryNormalizedName))
                    ?.Id;
            }

            var data = _dishes
                .Where(d => categoryId == null || d.CategoryId == categoryId)
                .ToList();

            // Берём ItemsPerPage из конфигурации, если нет — 3 по умолчанию
            int pageSize = _config.GetSection("ItemsPerPage").Get<int>();
            if (pageSize <= 0) pageSize = 3;

            int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);

            var listData = new ProductListModel<Dish>()
            {
                Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            result.Data = listData;

            if (data.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
            }

            return Task.FromResult(result);
        }

        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Dish>> GetProductByAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
