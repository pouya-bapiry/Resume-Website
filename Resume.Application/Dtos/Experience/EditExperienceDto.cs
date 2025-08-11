using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Dtos.Experience
{
    public class EditExperienceDto:CreateExperienceDto
    {
        #region Properties

        public long Id { get; set; }


        #endregion
        public enum EditExperienceResult
        {
            Success,
            Error,
            NotFound
        }
    }
}
