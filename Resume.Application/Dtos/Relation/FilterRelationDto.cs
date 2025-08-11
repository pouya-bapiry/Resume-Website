using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Relation
{
    public class FilterRelationDto
    {

        public long Id { get; set; }
        public string Fullname { get; set; }
        public string? Email { get; set; }
        public string Message { get; set; }
        public string CreateDate { get; set; }
    }
}
