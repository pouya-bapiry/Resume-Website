using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Education;
using Resume.Application.Dtos.User;
using Resume.Application.Services.Interface.Education;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Education;
using Resume.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Resume.Application.Services.implementation
{
    public class EducationService : IEducationService
    {
        #region Fields and Costructor
        private readonly IGenericRepository<Education> _educationRepository;

        public EducationService(IGenericRepository<Education> educationRepository)
        {
            _educationRepository = educationRepository;
        }



        #endregion
        #region Filter education
        public async Task<List<FilterEducationDto>> GetAllEducations()
        {
            return await _educationRepository
                .GetQuery()
                .AsQueryable()
                .Where(x => !x.isDelete)
                .Select(x => new FilterEducationDto
                {
                    Id = x.Id,
                    UniversityName = x.UniversityName,
                    EducationYear = x.EducationYear,
                    Description = x.Description,
                    CreateDate = x.CreateDate.ToStringShamsiDate(),
                }).OrderByDescending(x => x.Id)
                .ToListAsync();
            ;

        }

        #endregion
        #region Create

        public async Task<CreateEducationResult> CreateEducation(CreateEducationDto command)
        {
            var newEducation = new Education
            {
                UniversityName = command.UniversityName,
                EducationYear = command.EducationYear,
                Description = command.Description,
            };
            await _educationRepository.AddEntity(newEducation);
            await _educationRepository.SaveChanges();
            return CreateEducationResult.Success;
        }

        #endregion
        #region Edit

        //get for edit
        public async Task<EditEducationDto> GetForEdit(long id)
        {
            var user = await _educationRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return new EditEducationDto();
            }

            return new EditEducationDto()
            {
                Id = user.Id,    
                UniversityName = user.UniversityName,
                EducationYear = user.EducationYear,
                Description = user.Description,
            };

        }


        public async Task<EditEducationResult> EditEducation(EditEducationDto editEducation)
        {
            var education = await _educationRepository
            .GetQuery()
            .AsQueryable()
            .FirstOrDefaultAsync
            (x => x.Id == editEducation.Id);
          

            if (education == null)
            {
                {
                    return EditEducationResult.NotFound;
                }
            }
            education.Id = editEducation.Id;
           education.UniversityName=editEducation.UniversityName;
            education.EducationYear=editEducation.EducationYear;
            education.Description = editEducation.Description;
           education.UpdateDate=DateTime.Now;

             _educationRepository.EditEntity(education);
            await _educationRepository.SaveChanges();
            return EditEducationResult.Success;


            
        }


        #endregion


        #region Dispose
        public async ValueTask DisposeAsync()
        {
            if (_educationRepository != null)
            {
                _educationRepository.DisposeAsync();
            }
        }







        #endregion

    }
}
