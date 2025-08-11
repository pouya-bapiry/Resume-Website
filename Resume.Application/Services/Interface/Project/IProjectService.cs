using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Resume.Application.Dtos.Experience;
using Resume.Application.Dtos.Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Resume.Application.Dtos.Experience.CreateExperienceDto;

namespace Resume.Application.Services.Interface.Project
{
    public interface IProjectService : IAsyncDisposable
    {

        Task<List<FilterProjectDto>> GetAllProject();
        Task<CreateProjectResult> CreateProject(CreateProjectDto createProject, IFormFile projectImage);
        Task<EditProjectDto> GetForEdit(long id);
        Task<EditProjectResult> EditProject(EditProjectDto editProject);


    }
}
