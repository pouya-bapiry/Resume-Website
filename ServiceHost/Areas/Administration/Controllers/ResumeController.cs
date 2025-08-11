using Microsoft.AspNetCore.Mvc;
using Resume.Application.Dtos.Education;
using Resume.Application.Dtos.Experience;
using Resume.Application.Dtos.Skill;
using Resume.Application.Services.implementation;
using Resume.Application.Services.Interface.Education;
using Resume.Application.Services.Interface.Experience;
using Resume.Application.Services.Interface.Skill;
using Resume.Application.Services.Interface.User;
using Resume.Domain.Entities.User;
using static Resume.Application.Dtos.Experience.CreateExperienceDto;
using static Resume.Application.Dtos.Experience.EditExperienceDto;

namespace ServiceHost.Areas.Administration.Controllers
{
    public class ResumeController : AdminBaseController
    {
        #region Fields and ctor
        private readonly IEducationService _educationService;
        private readonly IExperienceService _experienceService;
        private readonly ISkillService _skillService;
        public ResumeController(IEducationService educationService, IExperienceService experienceService,ISkillService skillService)
        {
            _educationService = educationService;
            _experienceService = experienceService;
            _skillService = skillService;
        }

        #endregion
        #region Actions

        #region Education

        #region GetAll educations
        [HttpGet("education-list")]
        public async Task<IActionResult> FilterEducations()
        {
            var education = await _educationService.GetAllEducations();
            return View(education);
        }

        #endregion

        #region Create Education

        [HttpGet("create-education")]
        public IActionResult CreateEducation()
        {
            return View();
        }


        [HttpPost("create-education"), ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEducation(CreateEducationDto education)
        {
            if (!ModelState.IsValid)
            {
                return View(education);
            }

            var result = await _educationService.CreateEducation(education);

            switch (result)
            {
                case CreateEducationResult.Success:
                    return RedirectToAction("FilterEducations", "Resume", new { area = "Administration" });
                case CreateEducationResult.Error:
                    TempData["ErrorMessage"] = ErrorMessage;
                    break;
            }

            return View(education);
        }

        #endregion

        #region Edit
        //get
        [HttpGet("edit-education/{id}")]
        public async Task<IActionResult> EditEducation(long id)
        {
            var education = await _educationService.GetForEdit(id);
            ViewBag.UniversityName = education.UniversityName;

            if (education.Id == 0)
            {
                return RedirectToAction("NotFound", "Home");
            }


            return View(education);


        }
        [HttpPost("edit-education/{id}")]
        public async Task<IActionResult> EditEducation(EditEducationDto editEducation)
        {
            if (!ModelState.IsValid)
            {
                return View(editEducation);
            }
            var education = await _educationService.EditEducation(editEducation);
            switch (education)
            {
                case EditEducationResult.Success:
                    return RedirectToAction("FilterEducations", "Resume", new { area = "Administration" });
                case EditEducationResult.NotFound:
                    return RedirectToAction("PageNotFound", "Home");

            }
            return View(education);
        }

        #endregion


        #endregion

        #region experience
        #region get all exp
        [HttpGet("experience-list")]
        public async Task<IActionResult> FilterExperience()
        {
            var exp = await _experienceService.GetAllExperience();
            return View(exp);
        }
        #endregion


        #region Create exp
        [HttpGet("create-experience")]
        public IActionResult CreateExperience()
        {
            return View();
        }
        [HttpPost("create-experience")]
        public async Task<IActionResult> CreateExperience(CreateExperienceDto experience)
        {
            if (!ModelState.IsValid)
            {
                return View(experience);
            }

            var result = await _experienceService.CreateExperience(experience);

            switch (result)
            {
                case CreateExperienceResult.Success:
                    return RedirectToAction("FilterExperience", "Resume", new { area = "Administration" });
                case CreateExperienceResult.Error:
                    TempData["ErrorMessage"] = ErrorMessage;
                    break;
            }

            return View(experience);
        }

        #endregion

        #region edit exp

        //get
        [HttpGet("edit-experience/{id}")]
        public async Task<IActionResult> EditExperience(long id)
        {
            var experience = await _experienceService.GetForEdit(id);
            ViewBag.CompanyName = experience.CompanyName;

            if (experience.Id == 0)
            {
                return RedirectToAction("NotFound", "Home");
            }


            return View(experience);


        }
        [HttpPost("edit-experience/{id}")]
        public async Task<IActionResult> EditExperience(EditExperienceDto editExperience)
        {
            if (!ModelState.IsValid)
            {
                return View(editExperience);
            }
            var experience = await _experienceService.EditExperience(editExperience);
            switch (experience)
            {
                case EditExperienceResult.Success:
                    return RedirectToAction("FilterExperience", "Resume", new { area = "Administration" });
                case EditExperienceResult.NotFound:
                    return RedirectToAction("PageNotFound", "Home");

            }
            return View(experience);
        }


        #endregion


        #endregion

        #region Skill
        #region Get all
        [HttpGet("skill-list")]
        public async Task<IActionResult> FilterSkill()
        {
            var skill=await _skillService.GetAllSkills();
            return View(skill);
        }
        #endregion
        #region Create
        [HttpGet("create-skill")]
        public ActionResult CreateSkill()
        { 
        return View();
        }

        [HttpPost("create-skill")]
         public async Task<IActionResult> CreateSkill(CreateSkillDto skill)
        {
            if (!ModelState.IsValid)
            {
                return View(skill);
            }

            var result = await _skillService.CreateSkill(skill);

            switch (result)
            {
                case CreateSkillResult.Success:
                    return RedirectToAction("FilterSkill", "Resume", new { area = "Administration" });
                case CreateSkillResult.Error:
                    TempData["ErrorMessage"] = ErrorMessage;
                    break;
            }

            return View(skill);
        }

        #endregion
        #region Edit
        [HttpGet("edit-skill/{id}")]
        public async Task<IActionResult> EditSkill(long id)
        {
            var skill = await _skillService.GetForEdit(id);
            ViewBag.SkillTitle = skill.SkillTitle;

            if (skill.Id == 0)
            {
                return RedirectToAction("NotFound", "Home");
            }


            return View(skill);


        }
        [HttpPost("edit-skill/{id}")]
        public async Task<IActionResult> EditSkill(EditSkillDto editSkill)
        {
            if (!ModelState.IsValid)
            {
                return View(editSkill);
            }
            var skill = await _skillService.EditSkill(editSkill);
            switch (skill)
            {
                case EditSkillResult.Success:
                    return RedirectToAction("FilterSkill", "Resume", new { area = "Administration" });
                case EditSkillResult.Error:
                    return RedirectToAction("PageNotFound", "Home");

            }
            return View(skill);
        }


        #endregion

        #endregion
        #endregion

    }
}