using Microsoft.AspNetCore.Mvc;
using Resume.Application.Services.Interface.User;
using Resume.Domain.IdentityExtensions;

namespace ServiceHost.Areas.Administration.ViewComponents
{
    public class LeftSidebarViewComponent:ViewComponent
    {
        #region Feilds and constructor
        private readonly IUserService _userService;
        public LeftSidebarViewComponent(IUserService userService)
        {
            _userService = userService;
        }

        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userService.GetUserById(User.GetUserId());

            ViewData["User"] = await _userService.GetUserById(User.GetUserId());
            return View("LeftSidebar");
        }

    }
}
