using Resume.Application.Dtos.Education;
using Resume.Application.Dtos.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.Interface.Education
{
    public interface IEducationService: IAsyncDisposable
    {
      Task<List<FilterEducationDto>> GetAllEducations();
        Task<CreateEducationResult> CreateEducation(CreateEducationDto command);
        Task<EditEducationDto> GetForEdit(long id);
        Task<EditEducationResult> EditEducation(EditEducationDto editEducation);
    }
}
