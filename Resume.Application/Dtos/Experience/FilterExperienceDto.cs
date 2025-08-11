using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Experience
{
    public class FilterExperienceDto
    {
        public long Id { get; set; }
        public string CompanyName { get; set; }
        public string JobStartDate { get; set; }
        public string JobEndDate { get; set; }
        public string Description { get; set; }
        public string CreateDate { get; set; }

    }
}
