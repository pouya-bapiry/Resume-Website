using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Project;
using Resume.Application.Services.Interface.Project;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Project;
using Resume.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Resume.Application.Dtos.Experience.EditExperienceDto;

namespace Resume.Application.Services.implementation
{
    public class ProjectService : IProjectService
    {
        #region Fields and Ctor
        private readonly IGenericRepository<Project> _projectRepository;

        public ProjectService(IGenericRepository<Project> projectRepository)
        {
            _projectRepository = projectRepository;
        }



        #endregion

        #region GetAll
        public async Task<List<FilterProjectDto>> GetAllProject()
        {
            var project= await _projectRepository.GetQuery().AsQueryable().Where(x=> !x.isDelete).Select(x=> new FilterProjectDto
            {
                Id = x.Id,
                ProjectTitle=x.ProjectTitle,
                ProjectImage=x.ProjectImage,
                Description=x.Description,
                CreateDate=x.CreateDate.ToStringShamsiDate(),
            }).OrderByDescending(x=>x.Id).ToListAsync();
            return project;
        }

        #endregion


        #region Create
        public async Task<CreateProjectResult> CreateProject(CreateProjectDto createProject, IFormFile Image)
        {

            if (Image != null && Image.Length > 0)
            {
                var uploadFolder = Path.Combine("wwwroot/uploads");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Image.CopyToAsync(stream);
                }
                var project = new Project
                {
                    ProjectTitle = createProject.ProjectTitle,
                    ProjectImage = fileName,
                    Description = createProject.Description,
                };
                await _projectRepository.AddEntity(project);
                await _projectRepository.SaveChanges();
                return CreateProjectResult.Success;

            }
            return CreateProjectResult.Error;  
            
        }
        #endregion


        #region Edit
        //get
        public async Task<EditProjectDto> GetForEdit(long id)
        {            
            var project = await _projectRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x=>x.Id==id);
            if (project==null)
            {
                return new EditProjectDto();
            }
            return new EditProjectDto
            {
                Id = id,
                ProjectTitle = project.ProjectTitle,
                ProjectImage = project.ProjectImage,
                Description = project.Description,

            };
        }

        //edit
        public async Task<EditProjectResult> EditProject(EditProjectDto editProject)
        {
            var project=await _projectRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x=> x.Id==editProject.Id);


            if (project == null)
            {
                {
                    return EditProjectResult.NotFound;
                }
            }
            project.Id = editProject.Id;
            project.ProjectTitle = editProject.ProjectTitle;
            project.ProjectImage = editProject.ProjectImage;
           project.Description = editProject.Description;
            project.CreateDate = DateTime.Now;


            _projectRepository.EditEntity(project);
            await _projectRepository.SaveChanges();
            return EditProjectResult.Success;

        }


        #endregion

        #region dispose


        public async ValueTask DisposeAsync()
        {
            if (_projectRepository != null)
            { 
            
            _projectRepository.DisposeAsync();

            }

        }

      




        #endregion
    }
}
