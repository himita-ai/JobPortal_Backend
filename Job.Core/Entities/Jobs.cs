using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Core.Entities
{
    public class Jobs
    {
        public int JobId { get; set; }
        public int? RecruiterId { get; set; }
        public string JobTitle { get; set; }
        public string JobDescription { get; set; }
        public string Location { get; set; }
        public string Salary { get; set; }
        public int ExperienceRequired { get; set; }
        public string JobType { get; set; }
        public DateTime CreatedDate { get; set; }
      
    }
}
