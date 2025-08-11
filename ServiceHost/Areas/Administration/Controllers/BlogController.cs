using Microsoft.AspNetCore.Mvc;
using Resume.Application.Dtos.Blog.Article;
using Resume.Application.Dtos.Blog.ArticleCategory;
using Resume.Application.Dtos.Skill;
using Resume.Application.Services.Interface.Blog;
using Resume.Domain.Entities.Blog;
using Resume.Domain.Migrations;

namespace ServiceHost.Areas.Administration.Controllers
{
    public class BlogController : AdminBaseController
    {
        #region Fields

        private readonly IBlogService _blogService;



        #endregion


        #region Constructor

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        #endregion


        #region Article Category

        [HttpGet("article-category-list")]
        public async Task<IActionResult> FilterArticleCategory()
        {
            var category = await _blogService.GetAllArticleCategory();
            return View(category);
        }

        [HttpGet("create-article-category")]
        public IActionResult CreateArticleCategory()
        {
            return View();
        }


        [HttpPost("create-article-category")]
        public async Task<IActionResult> CreateArticleCategory(CreateArticleCategoryDto command)
        {
            var result = await _blogService.CreateArticleCategory(command);

            return result switch
            {
                true => RedirectToAction("FilterArticleCategory", "Blog", new { area = "Administration" }),
                false => RedirectToAction("PageNotFound", "Home")
            };
        }

        #endregion

        #region Article

        [HttpGet("article-list")]
        public async Task<IActionResult> FilterArticle()
        {
            var article = await _blogService.GetAllArticle();
            ViewBag.Category = await _blogService.GetAllArticleCategory();

            return View(article);
        }

        [HttpGet("create-article")]
        public async Task<IActionResult> CreateArticle()
        {
            var articleCategory = await _blogService.GetAllCategories();
            ViewBag.Category = articleCategory;

            return View();
        }

        [HttpPost("create-article"), ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateArticle(CreateArticleDto command, IFormFile articleImage)
        {

            if (!ModelState.IsValid)
            {
                return View(command);
            }
            var result = await _blogService.CreateArticle(command, articleImage);
            var categories = await _blogService.GetAllArticleCategory();
            ViewBag.Category = await _blogService.GetAllArticleCategory();

            switch (result)
            {
                case CreateArticleResult.Success:
                    return RedirectToAction("FilterArticle", "Blog", new { area = "Administration" });
                case CreateArticleResult.Error:
                    return RedirectToAction("CreateArticle", "Blog", new { area = "Administration" });

            }
            return View();

        }

        [HttpGet("edit-article/{id}")]
        public async Task<IActionResult> EditArticle(long id)
        {
            var edit = await _blogService.GetArticleForEdit(id);

            var articleCategory = await _blogService.GetAllCategories();
            ViewBag.Category = articleCategory;
            // ViewBag.SkillTitle = skill.SkillTitle;

            if (edit.Id == 0)
            {
                return RedirectToAction("NotFound", "Home");
            }


            return View(edit);


        }
        //[HttpPost("edit-article/{id}")]
        //public async Task<IActionResult> EditArticle(EditArticleDto editArticle, IFormFile ArticleImage)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View();
        //    }
        //    var edit = await _blogService.EditArticle(editArticle, ArticleImage);
        //    var categories = await _blogService.GetAllArticleCategory();
        //    ViewBag.Category = await _blogService.GetAllArticleCategory();
        //    switch (edit)
        //    {
        //        case true:
        //            return RedirectToAction("FilterArticle", "Blog", new { area = "Administration" });
        //        case false:
        //            return RedirectToAction("EditArticle", "Blog", new { area = "Administration" });

        //    }
        //    return View(edit);
        //}

        #endregion
    }
}
