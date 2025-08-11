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

            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IPasswordHasher, PasswordHasher>();
            services.AddTransient<IEducationService, EducationService>();
            services.AddTransient<IExperienceService, ExperinceService>();
            services.AddTransient<ISkillService, SkillService>();
            services.AddTransient<IContactService, ContactService>();
            services.AddTransient<IProjectService, ProjectService>();
            services.AddTransient<IRelationService, RelationService>();
            services.AddTransient<IBlogService, BlogService>();
            
            #endregion
        }
    }
}
