using Microsoft.AspNetCore.Mvc;
using Resume.Application.Dtos.Project;
using Resume.Application.Services.Interface.Project;
using System.Threading.Tasks;

namespace ServiceHost.Areas.Administration.Controllers
{
    public class ProjectController : AdminBaseController
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet("project-list")]
        public async Task<IActionResult> FilterProject()
        {
            var project = await _projectService.GetAllProject();
            return View(project);
        }

        [HttpGet("create-project")]
        public IActionResult CreateProject()
        {
            return View();

        }

        [HttpPost("create-project")]
        public async Task<IActionResult> CreateProject(CreateProjectDto project , IFormFile projectImage)
        {
            if (!ModelState.IsValid)
            {
                return View(project);
            }

            var result = await _projectService.CreateProject(project, projectImage);

            switch (result)
            {
                case CreateProjectResult.Success:
                    return RedirectToAction("FilterProject", "Project", new { area = "Administration" });


                case CreateProjectResult.Error:
                    TempData["ErrorMessage"] = ErrorMessage;
                    break;
            }

            return View(project);
        }

    }
}

