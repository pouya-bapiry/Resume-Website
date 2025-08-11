using Microsoft.AspNetCore.Mvc;
using Resume.Application.Services.Interface.Relation;
using Resume.Domain.Entities.User;

namespace ServiceHost.Areas.Administration.Controllers
{
    public class RelationController : AdminBaseController
    {
        private readonly IRelationService _relationService;

        public RelationController(IRelationService relationService)
        {
            _relationService = relationService;
        }

        [HttpGet("message-list")]
        public async Task<IActionResult> GetAllMessages()
        {
            var message = await _relationService.GetAllMessages();
            return View(message);
        }

        [HttpGet("messages/{id}")]
        public async Task<IActionResult> GetMessage(long id)
        {
            var result = await _relationService.GetMessage(id);

            ViewBag.Fullname = result.Fullname;
            if (result.Id == 0)
            {
                return RedirectToAction("NotFound", "Home");
            }
            return View(result);
        }
    }
}
