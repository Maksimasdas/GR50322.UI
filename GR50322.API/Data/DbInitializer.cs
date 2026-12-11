using GR50322.API.Data;
using GR50322.UI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR50322.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            // Uri проекта API (порт 7002, как в методичке)
            var uri = "https://localhost:7002/";

            // Получение контекста БД
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Выполнение миграций (на всякий случай, если база не создана)
            await context.Database.MigrateAsync();

            // Если база пустая - заполняем
            if (!context.Categories.Any() && !context.Dishes.Any())
            {
                // 1. Создаем категории
                var categories = new Category[]
                {
                    new Category { Name = "Стартеры", NormalizedName = "starters" },
                    new Category { Name = "Салаты", NormalizedName = "salads" },
                    new Category { Name = "Супы", NormalizedName = "soups" },
                    new Category { Name = "Основные блюда", NormalizedName = "main-dishes" },
                    new Category { Name = "Напитки", NormalizedName = "drinks" },
                    new Category { Name = "Десерты", NormalizedName = "desserts" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();

                // 2. Создаем блюда (обрати внимание на Image - путь к API)
                var dishes = new List<Dish>
                {
                    new Dish
                    {
                        Name = "Суп-Харчо",
                        Description = "Очень острый, невкусный",
                        Calories = 200,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "soups"),
                        Image = uri + "Images/Суп.jpg"
                    },
                    new Dish
                    {
                        Name = "Борщ",
                        Description = "Много сала, без сметаны",
                        Calories = 330,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "soups"),
                        Image = uri + "Images/Борщ.jpg"
                    },
                    new Dish
                    {
                        Name = "Котлета пожарская",
                        Description = "Хлеб - 80%, Морковь - 20%",
                        Calories = 635,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "main-dishes"),
                        Image = uri + "Images/Котлета.jpg"
                    },
                    new Dish
                    {
                        Name = "Макароны по-флотски",
                        Description = "С охотничьей колбаской",
                        Calories = 524,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "main-dishes"),
                        Image = uri + "Images/Макароны.jpg"
                    },
                    new Dish
                    {
                        Name = "Компот",
                        Description = "Быстро растворимый, 2 литра",
                        Calories = 180,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "drinks"),
                        Image = uri + "Images/Компот.jpg"
                    }
                };

                await context.Dishes.AddRangeAsync(dishes);
                await context.SaveChangesAsync();
            }
        }
    }
}