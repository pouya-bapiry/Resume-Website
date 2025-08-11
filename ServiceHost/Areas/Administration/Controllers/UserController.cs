using Microsoft.AspNetCore.Mvc;
using Resume.Application.Dtos.User;
using Resume.Application.Services.Interface;
using Resume.Application.Services.Interface.User;
using static Resume.Application.Dtos.User.CreateUserDto;

namespace ServiceHost.Areas.Administration.Controllers
{
    public class UserController : AdminBaseController
    {
        #region Fields

        private readonly IUserService _userService;

        #endregion

        #region Constructor
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        #endregion


        #region Actions

        #region User List


        [HttpGet("users-list")]
        public async Task<IActionResult> UserList(FilterUserDto filter)
        {
            var users=await _userService.GetAllUsers(filter);

            return View(users);
        }


        #endregion

        #region Create User
        [HttpGet("create-user")]
        public ActionResult CreateUser()
        {
            return View();
        }
        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser(CreateUserDto user, IFormFile avatar)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var Result=await _userService.CreateUser(user, avatar);

            switch (Result)
            {
                case CreateUserResult.DuplicateMobile:
                    TempData["DuplicateMobile"] = "شماره همراه تکراری می باشد";
                    return View(user);
                    case CreateUserResult.Success:
                    TempData["Success"] = "عملیات با موفقیت انجام شد";
                    return RedirectToAction("UserList", "User", new { area= "administration" });
                    case CreateUserResult.Error:
                    return View(user);
                   // default:
                    //return NotFound();
                    ;
                           
                    
            }

            return View(user);
        }



        #endregion

        #region Edit User

        [HttpGet("edit-user/{id}")]
        public async Task<IActionResult> EditUser(long id)
        {
            var user = await _userService.GetForEdit(id);

            ViewBag.Fullname = user.Fullname;
            if (user.Id==0) 
            {
            return RedirectToAction("NotFound", "Home");
            }
            return View(user);
        }
        [HttpPost("edit-user/{id}")]
        public async Task<IActionResult> EditUser(EditUserDto editUser, IFormFile avatar)
        {
            if (!ModelState.IsValid)
            {
                return View(editUser);
            }

            var result = await _userService.EditUser(editUser, avatar);

            switch (result)
            {
                case EditUserResult.NotFoundUser:
                    return RedirectToAction("PageNotFound", "Home");
                case EditUserResult.Success:
                    return RedirectToAction("UserList", "User");
            }

            return View();
        }
      
       
        #endregion

        #region Block Unblock
        [HttpGet("block-user/{id}")]
        public async Task<IActionResult> BlockUser(long id)
        {
           var user=await _userService.BlockUser(id);
            if (user==null)
            {
                return NotFound();
            }
            return RedirectToAction("UserList", "User", new { area = "Administration" });
        }

        [HttpGet("unblock-user/{id}")]
        public async Task<IActionResult> UnBlockUser(long id)
        {
            var user = await _userService.UnBlockUser(id);
            if (user == null)
            {
                return NotFound();
            }
            return RedirectToAction("UserList", "User", new { area = "Administration" });
        }
        #endregion
        #endregion

    }
}
