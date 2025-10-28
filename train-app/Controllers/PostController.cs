using Microsoft.AspNetCore.Mvc;
using train_app.Models.ViewModels;
using train_app.Services;

namespace train_app.Controllers;

public class PostController : Controller
{
    private readonly ILogger<PostController> _logger;
    private readonly PostServices _postService;

    public PostController(ILogger<PostController> logger, PostServices postService)
    {
        _logger = logger;
        _postService = postService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var entities = await _postService.GetAllPostsAsync();
            var viewModels = entities.Select(entity => new PostViewModel
            {
                Title = entity.PostTitle ?? string.Empty,
                Body = entity.PostBody ?? string.Empty,
                UserName = $"User {entity.AuthorUserKey}"
            }).ToList();
            ViewBag.postInfo = viewModels;
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gönderileri getirirken hata oluştu");
            return View(new List<PostViewModel>());
        }
    }
}