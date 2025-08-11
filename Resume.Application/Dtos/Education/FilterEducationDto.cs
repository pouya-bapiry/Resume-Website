using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Education
{
    public class FilterEducationDto
    {
        public long Id { get; set; }
        public string UniversityName { get; set; }
        public string EducationYear { get; set; }
        public string Description { get; set; }
        public string CreateDate { get; set; }
    }
}
