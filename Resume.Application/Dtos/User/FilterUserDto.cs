using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.User
{
    public class FilterUserDto
    {
        #region Properties
        public long Id { get; set; }
        public string Fullname { get; set; } 
        public string Mobile { get; set; }
        public string? Email { get; set; }
        public bool IsBlock { get; set; }
        public string? Avatar { get; set; }
        public string CreateDate { get; set; }
        #endregion
    }
}
