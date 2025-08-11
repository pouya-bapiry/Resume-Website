using Microsoft.AspNetCore.Mvc;
using Resume.Application.Services.Interface.Blog;

namespace ServiceHost.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet("article-list")]
        public async Task<IActionResult> FilterArticle()
        {
            var article = await _blogService.GetAllArticle();
            return View(article);
        }
        [HttpGet("get-article")]
        public async Task<IActionResult> GetArticle(long id)
        {
            var result = await _blogService.GetArticle(id);

            ViewBag.ArticleCategoryTitle = result.ArticleCategoryTitle;
            if (result.Id == 0)
            {
                return RedirectToAction("NotFound", "Home");
            }
            return View(result);
        }
    }
}
