using Resume.Application.Dtos.Experience;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Resume.Application.Dtos.Experience.CreateExperienceDto;
using static Resume.Application.Dtos.Experience.EditExperienceDto;

namespace Resume.Application.Services.Interface.Experience
{
    public interface IExperienceService : IAsyncDisposable
    {
        Task<List<FilterExperienceDto>> GetAllExperience();
        Task<CreateExperienceResult> CreateExperience(CreateExperienceDto createExperience);
        Task<EditExperienceDto> GetForEdit(long id);
        Task<EditExperienceResult> EditExperience(EditExperienceDto editExperience);
    }
}
