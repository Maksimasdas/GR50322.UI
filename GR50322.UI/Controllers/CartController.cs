using GR50322.UI.Domain.Models;
using GR50322.UI.Extensions;
using GR50322.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _productService;

        public CartController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: Cart/Index (Просмотр корзины)
        public IActionResult Index()
        {
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            return View(cart.CartItems);
        }

        // GET: Cart/add/{id} (Добавление в корзину)
        [Route("[controller]/add/{id:int}")]
        public async Task<IActionResult> Add(int id, string returnUrl)
        {
            // Получаем блюдо из API по его Id
            var response = await _productService.GetProductByAsync(id);

            if (response.Success && response.Data != null)
            {
                // Достаем корзину из сессии (или создаем новую, если её нет)
                var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();

                // Добавляем блюдо
                cart.AddToCart(response.Data);

                // Сохраняем корзину обратно в сессию
                HttpContext.Session.Set<Cart>("cart", cart);
            }

            // Возвращаем пользователя туда, откуда он пришел (на каталог)
            return Redirect(returnUrl ?? "/");
        }

        // GET: Cart/remove/{id} (Удаление из корзины)
        [Route("[controller]/remove/{id:int}")]
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            cart.RemoveItems(id);
            HttpContext.Session.Set<Cart>("cart", cart);

            return RedirectToAction("Index");
        }
    }
}