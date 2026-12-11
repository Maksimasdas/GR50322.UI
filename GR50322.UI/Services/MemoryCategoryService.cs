using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;

namespace GR50322.UI.Services
{
    public class MemoryCategoryService : ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            List<Category> categories = [
            new Category { Id = 1, Name="Стартеры", NormalizedName = "Starters"},
            new Category { Id = 2, Name="Салаты", NormalizedName="salads" },
            new Category { Id = 3, Name="Супы", NormalizedName="soups"},
            new Category { Id = 4, Name="Основные блюда", NormalizedName="main-dishes"},
            new Category { Id = 5, Name="Напитки", NormalizedName="drinks"},
            new Category { Id = 6, Name="Десерты", NormalizedName="desserts"}
         ];
            var result = new ResponseData<List<Category>>()
            {
                Data = categories,
                Success = true
            };
            return Task.FromResult(result);
        }
    }
}
