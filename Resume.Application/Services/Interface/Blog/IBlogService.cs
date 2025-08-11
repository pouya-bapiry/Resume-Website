using Microsoft.AspNetCore.Http;
using Resume.Application.Dtos.Blog.Article;
using Resume.Application.Dtos.Blog.ArticleCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.Interface.Blog
{
    public interface IBlogService:IAsyncDisposable
    {
        #region Article Category

        Task<List<FilterArticleCategoryDto>> GetAllArticleCategory();
        Task<bool> CreateArticleCategory(CreateArticleCategoryDto command);
        Task<List<ArticleCategoryListDto>> GetAllCategories();
        #endregion


        #region Article

        Task<List<FilterArticleDto>> GetAllArticle();
        Task<CreateArticleResult> CreateArticle(CreateArticleDto command, IFormFile articleImage);
        Task<EditArticleDto> GetArticleForEdit(long id);

        Task<EditArticleResult> EditArticle(EditArticleDto command, IFormFile articleImage);
        Task<FilterArticleDto> GetArticle(long id);


        #endregion
    }
}
