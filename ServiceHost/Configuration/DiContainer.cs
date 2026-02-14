using MarketPlace.Application.Services.Implementations;
using MarketPlace.Application.Services.Interfaces;
using Resume.Application.Services.implementation;
using Resume.Application.Services.Interface.Blog;
using Resume.Application.Services.Interface.Contact;
using Resume.Application.Services.Interface.Education;
using Resume.Application.Services.Interface.Experience;
using Resume.Application.Services.Interface.Project;
using Resume.Application.Services.Interface.Relation;
using Resume.Application.Services.Interface.Skill;
using Resume.Application.Services.Interface.User;
using Resume.Domain.Repository;

namespace ServiceHost.Configuration
{
    public static class DiContainer
    {
        public static void RegisterService(this IServiceCollection services)
        {
            #region Repositories

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            #endregion


            #region General Services

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IEducationService, EducationService>();
            services.AddScoped<IExperienceService, ExperinceService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IRelationService, RelationService>();
            services.AddScoped<IBlogService, BlogService>();
            
            #endregion
        }
    }
}
