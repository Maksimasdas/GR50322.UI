using GR50322.UI.Controllers;
using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using GR50322.UI.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace GR50322.Tests
{
    public class ProductControllerTests
    {
        private IProductService _productService;
        private ICategoryService _categoryService;

        public ProductControllerTests()
        {
            SetupData();
        }

        // 1. Проверка: Список категорий сохраняется во ViewData
        [Fact]
        public async Task IndexPutsCategoriesToViewData()
        {
            // Arrange
            var controller = new ProductController(_categoryService, _productService);

            // Act
            var response = await controller.Index(null);

            // Assert
            var view = Assert.IsType<ViewResult>(response);
            var categories = Assert.IsType<List<Category>>(view.ViewData["categories"]);
            Assert.Equal(6, categories.Count);
            Assert.Equal("Все", view.ViewData["currentCategory"]);
        }

        // 2. Проверка: Имя текущей категории сохраняется во ViewData
        [Fact]
        public async Task IndexSetsCorrectCurrentCategory()
        {
            // Arrange
            var categories = await _categoryService.GetCategoryListAsync();
            var currentCategory = categories.Data[0]; // Берем первую категорию (Стартеры)
            var controller = new ProductController(_categoryService, _productService);

            // Act
            var response = await controller.Index(currentCategory.NormalizedName);

            // Assert
            var view = Assert.IsType<ViewResult>(response);
            Assert.Equal(currentCategory.Name, view.ViewData["currentCategory"]);
        }

        // 3. Проверка: В случае ошибки возвращается NotFoundObjectResult
        [Fact]
        public async Task IndexReturnsNotFound()
        {
            // Arrange
            string errorMessage = "Test error";
            var categoriesResponse = new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = errorMessage
            };

            // Подменяем результат сервиса на ошибку
            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(categoriesResponse));
            var controller = new ProductController(_categoryService, _productService);

            // Act
            var response = await controller.Index(null);

            // Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            Assert.Equal(errorMessage, result.Value.ToString());
        }

        // Настройка имитации (Mock) сервисов
        private void SetupData()
        {
            _categoryService = Substitute.For<ICategoryService>();

            var categoriesResponse = new ResponseData<List<Category>>
            {
                Success = true,
                Data = new List<Category>
                {
                    new Category { Id = 1, Name = "Стартеры", NormalizedName = "starters" },
                    new Category { Id = 2, Name = "Салаты", NormalizedName = "salads" },
                    new Category { Id = 3, Name = "Супы", NormalizedName = "soups" },
                    new Category { Id = 4, Name = "Основные блюда", NormalizedName = "main-dishes" },
                    new Category { Id = 5, Name = "Напитки", NormalizedName = "drinks" },
                    new Category { Id = 6, Name = "Десерты", NormalizedName = "desserts" }
                }
            };

            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(categoriesResponse));

            _productService = Substitute.For<IProductService>();

            var productResponse = new ResponseData<ProductListModel<Dish>>
            {
                Success = true,
                Data = new ProductListModel<Dish>
                {
                    Items = new List<Dish> { new Dish { Id = 1 } },
                    CurrentPage = 1,
                    TotalPages = 1
                }
            };

            _productService.GetProductListAsync(Arg.Any<string>(), Arg.Any<int>())
                .Returns(Task.FromResult(productResponse));
        }
    }
}