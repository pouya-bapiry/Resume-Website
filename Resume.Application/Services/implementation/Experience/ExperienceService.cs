using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Experience;
using Resume.Application.Services.Interface.Experience;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Experience;
using Resume.Domain.Repository;
using static Resume.Application.Dtos.Experience.CreateExperienceDto;
using static Resume.Application.Dtos.Experience.EditExperienceDto;

namespace Resume.Application.Services.implementation
{
    public class ExperinceService : IExperienceService
    {
        #region Fields and ctor
        private readonly IGenericRepository<Experience> _experienceRepository;
        public ExperinceService(IGenericRepository<Experience> genericRepository)
        {
            _experienceRepository = genericRepository;
        }


        #endregion

        #region Get all
        public async Task<List<FilterExperienceDto>> GetAllExperience()
        {
            var exp = await _experienceRepository
          .GetQuery()
          .AsQueryable()
          .Where(x => !x.isDelete)
          .Select(x => new FilterExperienceDto
          {
              Id = x.Id,
              CompanyName = x.CompanyName,
              JobStartDate = x.JobStartDate,
              JobEndDate = x.JobEndDate,
              Description = x.Description,
              CreateDate = x.CreateDate.ToStringShamsiDate()

          }).OrderByDescending(x => x.Id).ToListAsync();
            return exp;
        }
        #endregion

        #region Create

        public async Task<CreateExperienceResult> CreateExperience(CreateExperienceDto createExperience)
        {
            var newExp = new Experience
            {
                CompanyName=createExperience.CompanyName,
                JobStartDate=createExperience.JobStartDate,
                JobEndDate=createExperience.JobEndDate,
                Description=createExperience.Description,

            };
            await _experienceRepository.AddEntity(newExp);
            await _experienceRepository.SaveChanges();
            return CreateExperienceResult.Success;
        }

        #endregion

        #region Edit
        //get
        public async Task<EditExperienceDto> GetForEdit(long id)
        {
            var user = await _experienceRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return new EditExperienceDto();
            }

            return new EditExperienceDto()
            {
                Id = user.Id,
                CompanyName = user.CompanyName,
                JobStartDate = user.JobStartDate,
                JobEndDate = user.JobEndDate,
                Description = user.Description,

                
            };
        }


        //edit

        public async Task<EditExperienceDto.EditExperienceResult> EditExperience(EditExperienceDto editExperience)
        {
            var exp = await _experienceRepository
         .GetQuery()
         .AsQueryable()
         .FirstOrDefaultAsync
         (x => x.Id == editExperience.Id);


            if (exp == null)
            {
                {
                    return EditExperienceResult.NotFound;
                }
            }
            exp.Id = editExperience.Id;
            exp.CompanyName = editExperience.CompanyName;
            exp.JobStartDate = editExperience.JobStartDate;
            exp.JobEndDate = editExperience.JobEndDate;
            exp.Description = editExperience.Description;   
            exp.CreateDate= DateTime.Now;   
            

            _experienceRepository.EditEntity(exp);
            await _experienceRepository.SaveChanges();
            return EditExperienceResult.Success;


        }

        #endregion

        #region Dispose
        public async ValueTask DisposeAsync()
        {
            if (_experienceRepository != null)
            {
                _experienceRepository.DisposeAsync();
            }
        }

       
        #endregion
    }
}
