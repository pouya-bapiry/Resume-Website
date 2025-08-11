using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Skill
{
    public class CreateSkillDto
    {

        [Display(Name = "عنوان مهارت")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(150, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد")]
        public string SkillTitle { get; set; }


        [Display(Name = "درصد توانایی مهارت")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد")]
        public string SkillPercent { get; set; }
    }
    public enum CreateSkillResult
    {
        Success,
        Error
    }
}
