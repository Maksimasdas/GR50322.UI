using GR50322.API.Controllers;
using GR50322.API.Data;
using GR50322.UI.Domain.Entities;
using GR50322.UI.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace GR50322.Tests
{
    public class DishesControllerTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<AppDbContext> _contextOptions;
        private readonly IWebHostEnvironment _environment;

        public DishesControllerTests()
        {
            _environment = Substitute.For<IWebHostEnvironment>();

            // Создаем соединение с SQLite в памяти
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _contextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            // Создаем базу данных и заполняем её тестовыми данными
            using var context = new AppDbContext(_contextOptions);
            context.Database.EnsureCreated();

            var categories = new Category[]
            {
                new Category { Name = "Супы", NormalizedName = "soups" },
                new Category { Name = "Основные блюда", NormalizedName = "main-dishes" },
                new Category { Name = "Напитки", NormalizedName = "drinks" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var dishes = new List<Dish>
            {
                new Dish { Name = "Суп-Харчо", Description = "Острый", Calories = 200, CategoryId = categories[0].Id },
                new Dish { Name = "Борщ", Description = "Со сметаной", Calories = 330, CategoryId = categories[0].Id },
                new Dish { Name = "Котлета", Description = "Пожарская", Calories = 635, CategoryId = categories[1].Id },
                new Dish { Name = "Макароны", Description = "По-флотски", Calories = 524, CategoryId = categories[1].Id },
                new Dish { Name = "Компот", Description = "Из сухофруктов", Calories = 180, CategoryId = categories[2].Id }
            };
            context.Dishes.AddRange(dishes);
            context.SaveChanges();
        }

        public void Dispose() => _connection?.Dispose();

        private AppDbContext CreateContext() => new AppDbContext(_contextOptions);

        // 1. Проверка фильтра по категории
        [Fact]
        public async Task ControllerFiltersCategory()
        {
            using var context = CreateContext();
            var category = context.Categories.First(c => c.NormalizedName == "soups");
            var controller = new DishesController(context, _environment);

            var response = await controller.GetDishes(category.NormalizedName, 1, 10);

            // Проверяем, что вернулся OkObjectResult (или ActionResult с Value)
            var responseData = response.Value as ResponseData<ProductListModel<Dish>>;

            Assert.NotNull(responseData);
            Assert.True(responseData.Success);
            Assert.Equal(2, responseData.Data.Items.Count); // В категории "Супы" 2 блюда
            Assert.All(responseData.Data.Items, d => Assert.Equal(category.Id, d.CategoryId));
        }

        // 2. Проверка подсчета страниц
        [Theory]
        [InlineData(2, 3)] // 5 блюд, размер 2 -> 3 страницы
        [InlineData(3, 2)] // 5 блюд, размер 3 -> 2 страницы
        public async Task ControllerReturnsCorrectPagesCount(int size, int qty)
        {
            using var context = CreateContext();
            var controller = new DishesController(context, _environment);

            var response = await controller.GetDishes(null, 1, size);
            var responseData = response.Value as ResponseData<ProductListModel<Dish>>;

            Assert.NotNull(responseData);
            Assert.Equal(qty, responseData.Data.TotalPages);
        }

        // 3. Проверка возврата нужной страницы
        [Fact]
        public async Task ControllerReturnsCorrectPage()
        {
            using var context = CreateContext();
            var controller = new DishesController(context, _environment);

            // При размере страницы 3 и 5 объектах на 2-й странице должно быть 2 объекта
            var response = await controller.GetDishes(null, 2, 3);
            var responseData = response.Value as ResponseData<ProductListModel<Dish>>;

            Assert.NotNull(responseData);
            Assert.Equal(2, responseData.Data.CurrentPage);
            Assert.Equal(2, responseData.Data.Items.Count);

            // Проверяем, что это именно 4-е и 5-е блюдо из базы (индексы 3 и 4)
            var expectedFirstItemId = context.Dishes.OrderBy(d => d.Id).Skip(3).First().Id;
            Assert.Equal(expectedFirstItemId, responseData.Data.Items[0].Id);
        }
    }
}