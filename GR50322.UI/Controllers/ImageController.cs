using GR50322.UI.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GR50322.UI.Controllers
{
    public class ImageController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ImageController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> GetAvatar()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Redirect("~/images/default-profile-picture.png");

            var user = await _userManager.FindByIdAsync(userId);

            if (user != null && user.Avatar != null && user.Avatar.Length > 0)
            {
                // Отдаем картинку из БД. 
                return File(user.Avatar, "image/jpeg");
            }

            // Если у юзера нет аватарки, перенаправляем на файл в wwwroot
            return Redirect("~/images/default-profile-picture.png");
        }
    }
}