using System;
using System.Collections.Generic;
using System.Text;

namespace GR50322.UI.Domain.Entities
{
    public class Dish
    {
        public int Id { get; set; } //ид блюда
        public string Name { get; set; } //название
        public string Description { get; set; } //описание
        public int Calories { get; set; } //калории
        public string? Image { get; set; } //путь к файлу изображения

        //навигационные свойства
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
