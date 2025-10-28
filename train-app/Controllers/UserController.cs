using Microsoft.AspNetCore.Mvc;
using train_app.Models.ViewModels;
using train_app.Services;

namespace train_app.Controllers;

public class UserController : Controller
{
    private readonly ILogger<UserController> _logger;
    private readonly UserService _userService;

    public UserController(ILogger<UserController> logger, UserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var entities = await _userService.GetAllUsersAsync();
            
            var viewModels = entities.Select(entity => new UserViewModel
            {
                FullName = entity.FullName,
                EmailAddress = entity.EmailAddress,
                PhoneNumber = entity.PhoneNumber
            }).ToList();
            ViewBag.userInfo = viewModels;
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcıları getirirken hata oluştu");
            return View(new List<UserViewModel>());
        }
    }
}