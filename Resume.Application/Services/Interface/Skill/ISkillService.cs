using Resume.Application.Dtos.Skill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.Interface.Skill
{
    public interface ISkillService : IAsyncDisposable
    {
        Task<List<FilterSkillDto>> GetAllSkills();
        Task<CreateSkillResult> CreateSkill(CreateSkillDto createSkill);
        Task<EditSkillDto> GetForEdit(long id);
        Task<EditSkillResult> EditSkill(EditSkillDto editSkill);

    }
}
