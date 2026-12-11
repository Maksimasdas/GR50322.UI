using GR50322.UI.Domain.Models;
using GR50322.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Получаем корзину из сессии (или создаем новую, если её нет)
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();

            // Передаем корзину в представление
            return View(cart);
        }
    }
}