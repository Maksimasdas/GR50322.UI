using GR50322.UI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GR50322.UI.Domain.Models
{
    public class CartItem
    {
        // Сам объект (блюдо)
        public Dish Item { get; set; } = default!;
        // Количество этого блюда в корзине
        public int Qty { get; set; }
    }
}
