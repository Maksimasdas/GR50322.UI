using GR50322.UI.Domain.Entities;
using GR50322.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GR50322.UI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class DeleteModel : PageModel
    {
        private readonly IProductService _productService;

        public DeleteModel(IProductService productService)
        {
            _productService = productService;
        }

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var response = await _productService.GetProductByAsync(id.Value);
            if (response.Data == null) return NotFound();
            Dish = response.Data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Dish != null)
            {
                await _productService.DeleteProductAsync(Dish.Id);
            }
            return RedirectToPage("./Index");
        }
    }
}