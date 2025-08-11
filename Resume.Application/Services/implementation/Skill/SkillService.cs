using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Skill;
using Resume.Application.Services.Interface.Skill;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Skills;
using Resume.Domain.Repository;

namespace Resume.Application.Services.implementation
{
    public class SkillService : ISkillService
    {
        #region fields
        private readonly IGenericRepository<Skill> _skillRepository;

        public SkillService(IGenericRepository<Skill> skillRepository)
        {
            _skillRepository = skillRepository;
        }



        #endregion

        #region filter
        public async Task<List<FilterSkillDto>> GetAllSkills()
        {
            var skillList = await _skillRepository.GetQuery().AsQueryable().Where(x => !x.isDelete).Select(x => new FilterSkillDto
            {
                Id = x.Id,
                SkillTitle = x.SkillTitle,
                SkillPercent = x.SkillPercent,
                CreateDate = DateTime.Now.ToStringShamsiDate(),

            }).OrderByDescending(x => x.Id).ToListAsync();
            return skillList;
        }
        #endregion

        #region Create

        public async Task<CreateSkillResult> CreateSkill(CreateSkillDto createSkill)
        {
            var skill = new Skill
            {
                SkillTitle = createSkill.SkillTitle,
                SkillPercent = createSkill.SkillPercent,

            };
            await _skillRepository.AddEntity(skill);
            await _skillRepository.SaveChanges();
            return CreateSkillResult.Success;
        }

        #endregion

        #region edit
        //get
        public async Task<EditSkillDto> GetForEdit(long id)
        {
            var skill = await _skillRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (skill == null)
            {

                return new EditSkillDto();

            }
            return new EditSkillDto
            {
                Id = skill.Id,
                SkillTitle = skill.SkillTitle,
                SkillPercent = skill.SkillPercent,


            };
        }



        //edit
        public async Task<EditSkillResult> EditSkill(EditSkillDto editSkill)
        {
            var command=await _skillRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x=>x.Id == editSkill.Id);

            if (command==null)
            {
                return EditSkillResult.Error;
            }
            command.Id = editSkill.Id;
            command.SkillTitle = editSkill.SkillTitle;
            command.SkillPercent = editSkill.SkillPercent;  
            command.CreateDate= DateTime.Now;

             _skillRepository.EditEntity(command);
            await _skillRepository.SaveChanges();
            return EditSkillResult.Success;
        }
        #endregion


        #region dispose
        public async ValueTask DisposeAsync()
        {
            if (_skillRepository != null)
            {

                _skillRepository.DisposeAsync();

            }

        }


        #endregion
    }
}
