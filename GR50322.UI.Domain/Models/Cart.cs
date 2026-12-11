using GR50322.UI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GR50322.UI.Domain.Models
{
    public class Cart
    {
        // Ключ - Id блюда, Значение - объект CartItem (блюдо + количество)
        public Dictionary<int, CartItem> CartItems { get; set; } = new();

        /// <summary>
        /// Добавить объект в корзину
        /// </summary>
        public virtual void AddToCart(Dish dish)
        {
            if (CartItems.ContainsKey(dish.Id))
            {
                // Если блюдо уже есть, просто увеличиваем количество
                CartItems[dish.Id].Qty++;
            }
            else
            {
                // Если нет - добавляем новый элемент с количеством 1
                CartItems.Add(dish.Id, new CartItem
                {
                    Item = dish,
                    Qty = 1
                });
            }
        }

        /// <summary>
        /// Удалить объект из корзины
        /// </summary>
        public virtual void RemoveItems(int id)
        {
            CartItems.Remove(id);
        }

        /// <summary>
        /// Очистить корзину
        /// </summary>
        public virtual void ClearAll()
        {
            CartItems.Clear();
        }

        /// <summary>
        /// Общее количество объектов в корзине
        /// </summary>
        public int Count => CartItems.Sum(item => item.Value.Qty);

        /// <summary>
        /// Общая калорийность (сумма калорий * количество)
        /// </summary>
        public double TotalCalories => CartItems.Sum(item => item.Value.Item.Calories * item.Value.Qty);
    }
}
