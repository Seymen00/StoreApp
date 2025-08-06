using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace StoreApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IServiceManager _manager;

        public UserController(IServiceManager manager)
        {
            _manager = manager;
        }
        public IActionResult Index()
        {
            var users = _manager.AuthService.GetAllUsers();
            ViewData["Title"] = "Users";
            return View(users);
        }
        public IActionResult Create()
        {
            ViewData["Title"] = "Create User";
            return View(new UserDtoForCreation()
            {
                Roles = new HashSet<string>(
                    _manager
                        .AuthService
                        .Roles
                        .Select(r => r.Name!)
                        .ToList())
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] UserDtoForCreation userDto)
        {
            if (!ModelState.IsValid)
            {
                return View(userDto); // client-side validation hatası varsa geri dön
            }

            var result = await _manager.AuthService.CreateUser(userDto);

            if (!result.Succeeded)
            {
                // Rolleri tekrar doldur çünkü sayfa yeniden yüklendiğinde boş geliyor olabilir
                userDto.Roles = new HashSet<string>(
                    _manager.AuthService.Roles.Select(r => r.Name!)
                );

                return View(userDto);
            }

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update([FromRoute(Name = "id")] string id)
        {
            var user = await _manager.AuthService.GetOneUserForUpdate(id);
            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] UserDtoForUpdate userDto)
        {
            if (ModelState.IsValid)
            {
                await _manager.AuthService.Update(userDto);
                return RedirectToAction("Index");
            }

            // Roller kaybolmasın diye tekrar yükle
            userDto.Roles = _manager.AuthService.Roles.Select(r => r.Name).ToHashSet();

            return View(userDto);
        }
        public async Task<IActionResult> ResetPassword([FromRoute(Name = "id")] string id)
        {
            return View(new ResetPasswordDto()
            {
                UserName = id
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordDto model)
        {
            var result = await _manager.AuthService.ResetPassword(model);
            return result.Succeeded
                ? RedirectToAction("Index")
                : View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOneUser([FromForm] UserDto userDto)
        {
            var result = await _manager
                .AuthService
                .DeleteOneUser(userDto.UserName);
            return result.Succeeded
                ? RedirectToAction("Index")
                : View();
        }
    }
}