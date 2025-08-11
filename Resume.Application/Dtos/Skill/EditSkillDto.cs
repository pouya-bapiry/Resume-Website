using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Skill
{
    public class EditSkillDto : CreateSkillDto
    {
        public long Id { get; set; }

        
    }
    public enum EditSkillResult
    {
        Success,
        Error
    }
}
