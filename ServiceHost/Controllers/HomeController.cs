using Microsoft.AspNetCore.Mvc;
using Resume.Application.Dtos.Contact;
using Resume.Application.Dtos.Relation;
using Resume.Application.Services.Interface.Contact;
using Resume.Application.Services.Interface.Relation;

namespace ServiceHost.Controllers
{
    public class HomeController : Controller
    {
       private readonly IRelationService _relationService;

        public HomeController(IRelationService relationService)
        {
            _relationService = relationService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("404-page-not-found")]
        public IActionResult NotFound()
        {
            return View();
        }

        [HttpGet("contact-me")]
        public IActionResult CreateNewMessage()
        {
            return View();
        }

        [HttpPost("contact-me")]
        public async Task<IActionResult> CreateNewMessage(CreateRelationDto command)
        {
            var result = await _relationService.SendNewMessage(command);

            switch (result)
            {
                case CreateRelationResult.Success:
                    return RedirectToAction("Index", "Home");
                case CreateRelationResult.Error:
                    break;
            }

            return View();
        }

    }
}
