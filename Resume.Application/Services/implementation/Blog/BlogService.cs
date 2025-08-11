using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Blog.Article;
using Resume.Application.Dtos.Blog.ArticleCategory;
using Resume.Application.Dtos.Skill;
using Resume.Application.Services.Interface.Blog;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Blog;
using Resume.Domain.Repository;

namespace Resume.Application.Services.implementation
{
    public class BlogService : IBlogService
    {
        #region fields and ctor


        private readonly IGenericRepository<ArticleCategory> _articleCategoryRepository;
        private readonly IGenericRepository<Article> _articleRepository;

        public BlogService(IGenericRepository<ArticleCategory> articleCategoryRepository, IGenericRepository<Article> articleRepository)
        {
            _articleCategoryRepository = articleCategoryRepository;
            _articleRepository = articleRepository;
        }
        #endregion

        #region ArticleCategory
        public async Task<bool> CreateArticleCategory(CreateArticleCategoryDto command)
        {
            var newCategory = new ArticleCategory
            {
                ArticleCategoryTitle = command.ArticleCategoryTitle,
                ArticleCategoryImage = null,
                ShortDescription = command.ShortDescription,
                Description = command.Description,

            };

            await _articleCategoryRepository.AddEntity(newCategory);
            await _articleCategoryRepository.SaveChanges();

            return true;
        }



        public async Task<List<FilterArticleCategoryDto>> GetAllArticleCategory()
        {
            return await _articleCategoryRepository
                .GetQuery()
                .AsQueryable()
                .Where(x => !x.isDelete)
                .Select(x => new FilterArticleCategoryDto
                {
                    Id = x.Id,
                    ArticleCategoryTitle = x.ArticleCategoryTitle,
                    ArticleCategoryImage = null,
                    ShortDescription = x.ShortDescription,
                    Description = x.Description,
                    CreateDate = x.CreateDate.ToStringShamsiDate()

                }).OrderByDescending(x => x.Id).ToListAsync();
        }



        public async Task<List<ArticleCategoryListDto>> GetAllCategories()
        {
            return await _articleCategoryRepository
                .GetQuery()
                .AsQueryable()
                .Select(x => new ArticleCategoryListDto()
                {
                    CategoryId = x.Id,
                    ArticleCategoryTitle = x.ArticleCategoryTitle
                }).ToListAsync();
        }

        #endregion

        #region Article
        public async Task<List<FilterArticleDto>> GetAllArticle()
        {
            return await _articleRepository
               .GetQuery()
               .AsQueryable()
               .Where(x => !x.isDelete)
               .Include(x => x.ArticleCategory)
               .Select(x => new FilterArticleDto
               {
                   Id = x.Id,
                   ArticleCategoryTitle = x.ArticleCategory.ArticleCategoryTitle,
                   ArticleTitle = x.ArticleTitle,
                   ArticleImage = x.ArticleImage,
                   ShortDescription = x.Description,
                   Description = x.Description,
                   CreateDate = x.CreateDate.ToStringShamsiDate()

               }).OrderByDescending(x => x.Id).ToListAsync();
        }

        public async Task<CreateArticleResult> CreateArticle(CreateArticleDto command, IFormFile articleImage)
        {
            if (articleImage != null && articleImage.Length > 0)
            {
                var uploadFolder = Path.Combine("wwwroot/uploads");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(articleImage.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await articleImage.CopyToAsync(stream);

                    var newArticle = new Article
                    {
                        ArticleCategoryId = command.CategoryId,
                        ArticleTitle = command.ArticleTitle,
                        ArticleImage = fileName,
                        ShortDescription = command.ShortDescription,
                        Description = command.Description,
                    };

                    await _articleRepository.AddEntity(newArticle);
                    await _articleRepository.SaveChanges();

                }

                return CreateArticleResult.Success;
            }
            return CreateArticleResult.Error;
        }

        public async Task<FilterArticleDto> GetArticle(long id)
        {
            var article = await _articleRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
            {
                return new FilterArticleDto();
            }
            return new FilterArticleDto
            {
                Id = id,
                ArticleTitle = article.ArticleTitle,
                ArticleImage = article.ArticleImage,
                ShortDescription = article.ShortDescription,
                Description = article.Description,
                CreateDate = article.CreateDate.ToStringShamsiDate(),

            };
        }
        public async Task<EditArticleDto> GetArticleForEdit(long id)
        {
            var article = await _articleRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (article == null)
            {
                return new EditArticleDto();
            }
            return new EditArticleDto
            {
                Id = id,
                ArticleTitle = article.ArticleTitle,
                ArticleImage = article.ArticleImage,
                ShortDescription = article.ShortDescription,
                Description = article.Description

            };
        }

        public async Task<EditArticleResult> EditArticle(EditArticleDto command, IFormFile articleImage)
        {
            var edit = await _articleRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == command.Id);

            if (edit == null)
            {
                return EditArticleResult.Error;
            }
            if (articleImage != null && articleImage.Length > 0)
            {
                var uploadFolder = Path.Combine("wwwroot/uploads");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(articleImage.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await articleImage.CopyToAsync(stream);
                }
                edit.Id = command.Id;
                edit.ArticleCategoryId = command.CategoryId;
                edit.ArticleTitle = command.ArticleTitle;
                edit.ArticleImage = fileName;
                edit.ShortDescription = command.ShortDescription;
                edit.Description = command.Description;
                edit.CreateDate = DateTime.Now;

                _articleRepository.EditEntity(edit);
                await _articleRepository.SaveChanges();
                return EditArticleResult.Success;
            }
            return EditArticleResult.Error;
        }

        #endregion

            #region Dispose
        public async ValueTask DisposeAsync()
        {
            if (_articleCategoryRepository != null)
            {
                await _articleCategoryRepository.DisposeAsync();
            }

        }






        #endregion
    }
}
