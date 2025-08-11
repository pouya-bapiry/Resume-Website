using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.User
{
    public class EditUserDto : CreateUserDto
    {
        public long Id { get; set; }
    }
    public enum EditUserResult
    {
        Success,
        NotFoundUser,
        Error
    }
}
