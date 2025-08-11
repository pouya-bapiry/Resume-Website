using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Education
{
    public class EditEducationDto:CreateEducationDto
    {
        #region Properties
        public long Id { get; set; }
    


        #endregion
    }

    public enum EditEducationResult
    {
        Success, 
        NotFound,
        Error
       
    }
}

