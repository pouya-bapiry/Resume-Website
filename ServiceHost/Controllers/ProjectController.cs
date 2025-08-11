using Microsoft.AspNetCore.Mvc;
using Resume.Application.Services.Interface.Project;
using ServiceHost.Areas.Administration.Controllers;

namespace ServiceHost.Controllers
{
    public class ProjectController : SiteBaseController
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet("project-list")]
        public async Task<IActionResult> Projects()
        {
            var project = await _projectService.GetAllProject();
            return View(project);
        }
    }
}
