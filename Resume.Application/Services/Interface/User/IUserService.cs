using Microsoft.AspNetCore.Http;
using Resume.Application.Dtos.User;
using static Resume.Application.Dtos.User.CreateUserDto;

namespace Resume.Application.Services.Interface.User
{
    public interface IUserService : IAsyncDisposable
    {
        Task<bool> IsUserExistByMobile(string mobile);
        Task<List<FilterUserDto>>GetAllUsers(FilterUserDto filter);
        Task<UserDetailDto> GetUserDetail();
        public Task<CreateUserResult> CreateUser(CreateUserDto user, IFormFile avatarImage);
        Task<EditUserDto> GetForEdit(long id);
        Task<EditUserResult> EditUser(EditUserDto command,IFormFile avatarImage);
        Task<bool> BlockUser(long id);
        Task<bool> UnBlockUser(long id);
        Task<LoginUserResult> LoginUser(LoginUserDto userLogin);
        Task<Resume.Domain.Entities.User.User> GetUserByMobile(string mobile);    
        Task<UserDetailDto> GetUserById(long id);
        Task<string> GetStoredSalt(string mobile);
        Task<string> GetStoredPassword(string mobile);
    }
}
