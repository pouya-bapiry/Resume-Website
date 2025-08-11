using MarketPlace.Application.Services.Implementations;
using MarketPlace.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.User;
using Resume.Application.Services.Interface.User;
using Resume.Application.Utilities;
using Resume.Domain.Entities.User;
using Resume.Domain.Repository;
using static Resume.Application.Dtos.User.CreateUserDto;

namespace Resume.Application.Services.implementation
{
    public class UserService : IUserService
    {
        #region Fields and Constructor

        private readonly IGenericRepository<User> _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        public UserService(IGenericRepository<User> userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        #endregion

        #region Exist by mobile
        public async Task<bool> IsUserExistByMobile(string mobile)
        {
            return await _userRepository.GetQuery().AsQueryable().AnyAsync(x => x.Mobile == mobile);
        }
        #endregion

        #region CreateUser
        public async Task<CreateUserResult> CreateUser(CreateUserDto user, IFormFile avatarImage)
        {
            var salt = NewHashPassword.GenerateSalt();
            var hashPassword = NewHashPassword.HashPassword(user.Password, salt);
            if (!await IsUserExistByMobile(user.Mobile))
            {
                if (avatarImage != null && avatarImage.Length > 0)
                {
                    var uploadFolder = Path.Combine("wwwroot/uploads");

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(avatarImage.FileName);
                    var filePath = Path.Combine("wwwroot/uploads", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await avatarImage.CopyToAsync(stream);
                    }
                    // var hashPassword = _passwordHasher.EncodePasswordMd5(user.Password);
                    var newUser = new User
                    {
                        Fullname = user.Fullname,
                        Email = user.Email,
                        Mobile = user.Mobile,
                        BirthDate = user.BirthDate,
                        BirthPlace = user.BirthPlace,
                        Description = user.Description,
                        Twitter = user.Twitter,
                        Instagram = user.Instagram,
                        Password = hashPassword,
                        ConfirmPassword = hashPassword,
                        PasswordSalt = salt,
                        IsBlock = false,
                        Avatar = fileName
                    };
                    await _userRepository.AddEntity(newUser);
                    await _userRepository.SaveChanges();
                    return CreateUserResult.Success;
                }





            }
            
            
                return CreateUserResult.DuplicateMobile;
            
        }
        #endregion

        #region Filter User

        public async Task<List<FilterUserDto>> GetAllUsers(FilterUserDto filter)
        {
            var query = _userRepository.GetQuery().AsQueryable();
            var allUsers = query.Select(x => new FilterUserDto
            {
                Id = x.Id,
                Fullname = x.Fullname,
                Email = x.Email,
                Mobile = x.Mobile,
                IsBlock = x.IsBlock,
                Avatar = x.Avatar,
                CreateDate = x.CreateDate.ToStringShamsiDate(),

            }).ToListAsync();

            return await allUsers;

        }

        #endregion

        #region Edit
        //get for edit

        public async Task<EditUserDto> GetForEdit(long id)
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return new EditUserDto();
            }



            return new EditUserDto
            {
                Id = id,
                Fullname = user.Fullname,
                Email = user.Email,
                Mobile = user.Mobile,
                BirthPlace = user.BirthPlace,
                BirthDate = user.BirthDate,
                Description = user.Description,
                Twitter = user.Twitter,
                Instagram = user.Instagram,
                Password = user.Password,
                ConfirmPassword = user.ConfirmPassword,
                PasswordSalt = user.PasswordSalt,
                IsBlock = user.IsBlock,
                Avatar = user.Avatar,


            };
        }
        //Edit
        public async Task<EditUserResult> EditUser(EditUserDto command, IFormFile avatarImage)
        {
            var user = await _userRepository
                .GetQuery()
                .AsQueryable()
                .FirstOrDefaultAsync
                (x => x.Id == command.Id);
            // var hashPassword = _passwordHasher.EncodePasswordMd5(user.Password);

            var salt = NewHashPassword.GenerateSalt();
            var hashPassword = NewHashPassword.HashPassword(user.Password, salt);

            if (user.Id == 0)
            {
                return EditUserResult.NotFoundUser;
            }

            if (avatarImage != null && avatarImage.Length > 0)
            {
                var uploadFolder = Path.Combine("wwwroot/uploads");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(avatarImage.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await avatarImage.CopyToAsync(stream);
                }

                user.Fullname = command.Fullname;
                user.Email = command.Email;
                user.Mobile = command.Mobile;
                user.BirthPlace = command.BirthPlace;
                user.BirthDate = command.BirthDate;
                user.Description = command.Description;
                user.Twitter = command.Twitter;
                user.Instagram = command.Instagram;
                user.Password = hashPassword;
                user.ConfirmPassword = hashPassword;
                user.PasswordSalt = salt;
                user.IsBlock = command.IsBlock;
                user.Avatar = fileName;
                user.UpdateDate = DateTime.Now;

                _userRepository.EditEntity(user);
                await _userRepository.SaveChanges();
                return EditUserResult.Success;
            }
            return EditUserResult.Success;
        }

        #endregion
        #region Block UnBlock
        public async Task<bool> BlockUser(long id)
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return false;

            }
            user.IsBlock = true;

            _userRepository.EditEntity(user);
            await _userRepository.SaveChanges();
            return true;
        }

        public async Task<bool> UnBlockUser(long id)
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return false;

            }
            user.IsBlock = false;

            _userRepository.EditEntity(user);
            await _userRepository.SaveChanges();
            return true;
        }
        #endregion

        #region User Details
        public async Task<UserDetailDto> GetUserDetail()
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => !x.isDelete);

            if (user == null)
            {
                return new UserDetailDto();
            }

            return new UserDetailDto
            {
                Fullname = user.Fullname,
                Email = user.Email,
                Mobile = user.Mobile,
                BirthDate = user.BirthDate,
                BirthPlace = user.BirthPlace,
                Description = user.Description,
                Avatar = user.Avatar
            };
        }
        #endregion

        #region Login

        public async Task<LoginUserResult> LoginUser(LoginUserDto userLogin)
        {

            var storedSalt = await GetStoredSalt(userLogin.Mobile);
            var storedHashPassword = await GetStoredPassword(userLogin.Mobile);
            var hashPassword = NewHashPassword.HashPassword(userLogin.Password, storedSalt);
            var isPasswordValid = NewHashPassword.CompareHashes(hashPassword, storedHashPassword);

            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Mobile == userLogin.Mobile && x.Password == hashPassword);

            if (user == null)
            {
                return LoginUserResult.Error;
            }
            return isPasswordValid ? LoginUserResult.Success : LoginUserResult.Error;

        }

        public async Task<string> GetStoredSalt(string mobile)
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Mobile == mobile);
            return user.PasswordSalt;
        }

        public async Task<string> GetStoredPassword(string mobile)
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Mobile == mobile);
            return user.Password;
        }
        public async Task<User> GetUserByMobile(string mobile)
        {
            var user = await _userRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Mobile == mobile);

            return new User
            {
                Fullname = user.Fullname,
                Mobile = user.Mobile,
                Password = user.Password,
                Avatar = user.Avatar

            };
        }


        #endregion


        #region GetUserById

        public async Task<UserDetailDto> GetUserById(long id)
        {
            var user = await _userRepository.GetEntityById(id);

            if (user == null)
            {
                return null;
            }

            return new UserDetailDto
            {
                Id = user.Id,
                Fullname = user.Fullname,
                Mobile = user.Mobile,
                Email = user.Email,
                Avatar = user.Avatar,
                IsBlock = user.IsBlock
            };
        }

        #endregion

        #region Dispose
        public async ValueTask DisposeAsync()
        {
            if (_userRepository != null)
            {
                _userRepository.DisposeAsync();
            }
        }

















        #endregion

    }
}
